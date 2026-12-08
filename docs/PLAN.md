# Reactor.Forge

Server-driven UI for .NET MAUI and MauiReactor. The server sends a layout. The app assembles it from registered components. Feature flags and copy changes ship by changing the payload, not by submitting a new build.

The structure carries no domain data. A second JSON document carries the data. `Forge.Render` binds one to the other while it builds the MauiReactor tree.

Composition is the point. A screen is primitives inside primitives. A card is a template of those same primitives. Forge registers the MauiReactor primitive set itself, so an app writes only the components it invented and the primitives it wants to replace.

Date: 2026-12-04.

## Packages

| Project | Namespace | Call |
|---|---|---|
| `src/ReactorForge.DSL` | `ReactorForge.DSL` | `ForgeDsl` builds the document on the server. |
| `src/ReactorForge` | `ReactorForge` | `Forge` parses and renders it on the client. |

`Forge` is a static type, in the same way Reactor.Motion exposes `Motion`. `ForgeDsl` is the server builder. The MAUI client does not reference the DSL. The ASP.NET host does not reference the MAUI client. Both sides share the document shape.

`samples/Api` is the local host. It is not a package.

## Two kinds of UI

Declarative, and sent in the document:

- Which components appear, and in what order.
- Which data key feeds a label, an image, or a list.
- Which action opens a screen, opens a popup, or submits a form.
- Which motion plays on which node.

Imperative, and written in the app:

- The navigation shell, the back stack, and the edge swipe.
- Drag, pinch, scrubbing, audio, and the lock screen.
- Drawing that has to stay at sixty frames a second.
- Auth and payment.

## Document

A document has a version, a map of component templates, and a map of screens.

```json
{
  "version": "2026-12-04.1",
  "components": {},
  "screens": {}
}
```

`Forge.Parse` reads this JSON, checks it, and caches the result for that version. A later fetch with the same version reuses the cached tree. `Forge.Render` is the hot path.

## Composition

A complex component is a named template of smaller ones. `prayer-card` is not a C# class. It is a `vStack`, a tap, and two `label` nodes. The server rearranges the card by editing that template. The same template can sit on more than one screen.

```json
{
  "components": {
    "prayer-card": {
      "name": "vStack",
      "actions": [
        { "source": "tap", "navigate": { "screen": "player" } }
      ],
      "motions": [
        { "name": "fade-in", "target": "title" }
      ],
      "children": [
        { "name": "label", "id": "title", "value": "title", "properties": { "fontSize": 22, "textColor": "#FFFFFF" } },
        { "name": "label", "value": "author.city", "properties": { "fontSize": 14, "textColor": "#9CA3AF" } }
      ]
    }
  },
  "screens": {
    "home": {
      "name": "collectionView",
      "items": "prayers",
      "children": [ { "name": "prayer-card" } ]
    },
    "player": {
      "name": "page",
      "children": [
        { "name": "label", "value": "title" },
        { "name": "label", "value": "author.city" }
      ]
    }
  }
}
```

`Render` resolves a name in this order:

1. A template in this document's `components` map expands in place.
2. Otherwise the client registry supplies the factory.

A template is a new name. It does not replace a primitive. Replacing `label` is a client registration, and every template that uses `label` then gets that factory.

## Registry

Forge registers the MauiReactor primitives before the app starts. The document name is the factory name in camelCase: `label`, `button`, `image`, `entry`, `vStack`, `hStack`, `grid`, `scrollView`, `collectionView`, and the rest of the MauiReactor set. An app does not register those to use them.

`Forge.Component` adds a name or replaces one. The same call does both. A second registration of an existing name replaces the factory.

```csharp
Forge.Component("badge", (value, children, actions, style) =>
    Border(Label(value.GetValue<string>()).Apply(style)));

Forge.Component("label", (value, children, actions, style) =>
    Label(value.GetValue<string>()).Apply(style).TextColor(Colors.White));
```

`badge` is new. The second call overrides the built-in `label`. A template, a screen, or another component that names `label` uses the override. A scrubber or a map is registered the same way and then placed in a template as a leaf. The server decides where it sits. The app decides how it draws.

## Data

The data document is separate:

```json
{
  "prayers": [
    { "id": "p1", "title": "Morning Prayer", "author": { "city": "Kigali" } }
  ]
}
```

```csharp
Forge.Render(document, "home", data);
```

A string `value` or `items` is a key path into that JSON, not text and not a C# property path. `author.city` means: index `author`, then index `city`. The current row is the scope, so `title` reads the row's title. A nested list gives the inner row the name `item` and keeps the outer row's name. An object in `value` is an expression, defined below. A path whose first segment is `state` reads the screen state bag instead of the row.

`Parse` splits each key once and stores the segments on the node. `Render` walks a `JsonNode` with those segments. It does not call `GetProperty`, and it does not compile expression trees. Both of those break an iOS AOT publish. Dictionary and `JsonNode` indexing do not.

A built-in `label` turns the resolved value into `Label(...)`, applies the packed style, and attaches the node's `actions`. A built-in `vStack` does the same with its children. An override receives that same packed style. `Apply` writes every property the document set. A typed custom leaf deserializes its own properties with the app's `JsonSerializerContext`. That is the AOT-safe serializer. Forge never learns the `Prayer` type.

## Node

Every node in a template or a screen has the same shape. A field the node does not use is omitted.

| Field | Role |
|---|---|
| `name` | Primitive or template name. |
| `id` | Address a motion uses. |
| `value` | A key path, or an expression, for a single-value primitive such as a label. |
| `items` | Key path of the array a collection repeats. |
| `when` | An expression. A false result skips the node and its children. |
| `children` | Nested nodes. For a collection, the children are prototypes. |
| `actions` | What the node can do: open a screen, open a popup, set state, or submit a form. |
| `motions` | Named Reactor.Motion recipes. Tracks and timing stay in the recipe. |
| `properties` | Every settable property of that primitive. Omitted keys keep the control default. |
| `state` | Initial screen state. Literals only. Read later as `state.<key>`. |

## Properties

Color, font size, font family, corner radius, padding, margin, background, opacity, spacing, width, height, and every other settable property of a MauiReactor primitive travel in the document. A key the document omits keeps the control's default.

They sit under `properties`, so a control property cannot collide with `name`, `id`, `value`, `items`, `children`, `actions`, or `motions`.

```json
"properties": {
  "textColor": "#FFFFFF",
  "fontSize": 22,
  "cornerRadius": 12,
  "padding": { "left": 16, "top": 8, "right": 16, "bottom": 8 },
  "backgroundColor": { "path": "theme.card" }
}
```

A literal is presentation and belongs in the structure. `"Morning Prayer"` stays in the data document. A property that follows the row or the screen state is an expression, the same language as `value`.

The generator runs when Reactor.Forge is compiled. It is not part of a payload change. A shipped app already contains every setter the generator saw, which is what lets the server change a color, a size, a radius, or the tree without a new build. A later app build is only for a primitive or a property that did not exist in that binary, or for behavior that stays in code: the shell, a motion recipe that was never registered, audio, auth.

`Parse` pays the conversion cost. That generator emits, for each primitive, a property id, a converter, and a direct applier. `textColor` becomes a `Color`. `fontSize` becomes a `double`. A thickness or a corner radius becomes that struct. An enum name becomes the enum. A `path` stores key segments instead of a converted value. Each property the document actually sets is one record: the id, and either the converted value or the path. Unset properties are absent. The converted values live in typed buffers, so a `Color` is not boxed. The version cache stores those records. The hex string is parsed once.

`Render` switches on the id and calls the generated setter. It does not look up a property name, and it does not reflect. A label that sets `textColor` does not also assign font size, padding, or opacity. A collection row does not copy the records. Every row reads the one list on the template. Only expressions are evaluated per row. A property that folded to a literal at `Parse` is not read again.

An unknown property name fails at `Parse`.

`Label("title").TextColor("#FFFFFF").FontSize(22).CornerRadius(12)` writes `properties`. It does not build a `VisualNode`. The client generator does not emit those methods again.

## Expressions

A string is a path. An object is an expression. `Parse` lowers either one into a flat opcode list. `Render` switches on those opcodes against the current row and the screen state. It does not compile a C# expression, and it does not reflect.

```json
{ "concat": [ { "path": "author.city" }, ", ", { "path": "author.country" } ] }
{ "if": [ { "eq": [ { "path": "kind" }, "audio" ] }, "Audio", "Article" ] }
```

The opcode set is fixed: `path`, `lit`, `eq`, `ne`, `lt`, `gt`, `and`, `or`, `not`, `add`, `sub`, `mul`, `div`, `concat`, `if`, `coalesce`. An expression with no `path` folds to a literal at `Parse`. The version cache stores the opcodes. A new formula in a payload uses this set and needs no app build. A new opcode does.

`when` uses the same list. A false result skips the node, so the children are not built.

```csharp
ForgeDsl.Label(ForgeDsl.Concat(ForgeDsl.Path("author.city"), ", ", ForgeDsl.Path("author.country")))
    .When(ForgeDsl.Eq(ForgeDsl.Path("kind"), "article"));
```

There is no loop and no user-defined function. Those stay out so the switch stays small.

## State

Screen state is UI state the payload can change without a new data document: which filter is selected, whether a section is expanded. Domain data stays in the data document.

```json
"state": { "filter": "all", "expanded": false }
```

```json
{ "source": "tap", "set": { "expanded": { "not": { "path": "state.expanded" } } } }
```

`set` evaluates its expressions and stores literals in the screen bag. `Render` keeps the cached document and reads the bag for any path that starts with `state`. A `set` runs `Render` again. MauiReactor then diffs the tree.

`Parse` records which state keys each expression reads. An `entry` writes its `id` into that bag on every keystroke and does not run `Render` unless some other node reads that key.

## Forms

An input with an `id` is a field. The `id` is the state key. The `value` expression seeds the key when the bag does not already hold it. The native control keeps the caret. The document does not contain what the user typed.

```json
{ "name": "entry", "id": "title", "value": "draft.title" }
{ "source": "submit", "form": "prayer", "fields": ["title", "body"] }
```

```csharp
Forge.Submit((form, fields, item, state) => { });
```

`fields` on the action is the subset to send. When it is omitted, the snapshot contains every input `id` on the screen. The app performs the submit.

## Prototypes

A collection's children are prototypes, in order. For each row, the first child whose `when` is true is the row. A child with no `when` matches any row that reached it. A collection with one child and no `when` repeats that child, which is today's list.

```csharp
ForgeDsl.CollectionView("feed",
    ForgeDsl.Use("article-card").When(ForgeDsl.Eq(ForgeDsl.Path("kind"), "article")),
    ForgeDsl.Use("audio-card").When(ForgeDsl.Eq(ForgeDsl.Path("kind"), "audio")));
```

The opcode lists stay on the prototypes. A row runs `when` until one matches, then builds that one template.

## Navigation

Opening a page is one action. The same `actions` list can open a popup or submit a form. The payload does not contain a back stack.

```json
{ "source": "tap", "navigate": { "page": "player" } }
{ "source": "tap", "popup": "confirm" }
{ "source": "submit", "form": "prayer", "fields": ["title", "body"] }
```

`Render` calls the handler for that render with one intent, the current row, and the screen state. The app owns the page and the back stack:

```csharp
onTap: tap =>
{
    switch (tap)
    {
        case OpenUrl open:
            break;
        case ShowPage shown:
            break;
        case GoBack back:
            break;
    }
};
```

The player screen is rendered with the prayer the app loaded for that row. Going back is an action, `{ "action": "back" }`, and does not name a page. The app opens the popup and performs the submit. The document only names them.

A url names another document.

```json
{ "action": "navigate", "url": { "path": "href" }, "presentation": "sheet" }
```

A string is that address. A path is read from the tapped row. A relative url resolves against the current document. The row is the next page's data. A page name renders a page in the current document. `presentation` is `push` or `sheet`. The host performs it. `ForgeView` reports the tap and keeps no history.

## Motion

A motion is an instruction on the node, not a value on a label. `name` is the recipe the app registered with Reactor.Motion. That recipe keeps the tracks and the timing: `FadeIn`, `WithDuration`, `WithDelay`, `WithEasing`, and `Motion.Stagger`.

The document names the recipe. `target` is the child `id` it plays on. When `target` is omitted, the recipe plays on the node that carries the motion. `after` is another motion's name on that node. `stagger` is the step, in milliseconds, between repeated rows. `Motion.Then` sequences beats inside one recipe, and `Motion.Stagger` offsets that recipe's own targets. Drag, pinch, and scrub stay in the app.

```json
{ "name": "fade-in", "target": "title" }
{ "name": "slide-in", "target": "card", "after": "fade-in", "stagger": 40 }
```

```csharp
Forge.Motion("fade-in", () =>
    Motion.Define(m => m.FadeIn().WithDuration(280).WithDelay(80)));
```

`Render` builds the children, then plays each motion on the way back up. The page still only receives the `VisualNode` from `Forge.Render`. The default trigger is the node appearing.

## Server DSL

`ForgeDsl` is how the ASP.NET host builds the document above. The host returns that document. It does not return MauiReactor nodes.

```csharp
ForgeDsl.Define("prayer-card",
    ForgeDsl.VStack(
        ForgeDsl.Label("title").Id("title").FontSize(22).TextColor("#FFFFFF"),
        ForgeDsl.Label("author.city").FontSize(14).TextColor("#9CA3AF"))
    .On("tap", ForgeDsl.Navigate("player"))
    .Motion(ForgeDsl.Play("fade-in", target: "title")));

ForgeDsl.Screen("home",
    ForgeDsl.CollectionView("prayers", ForgeDsl.Use("prayer-card")));
```

Each MauiReactor primitive has a matching `ForgeDsl` method, and each of its setters has a `ForgeDsl` method. `Define` stores a template. `Use` places it.

## What this design refuses

- Reflection over app types, and `Expression.Compile()`, because iOS AOT cannot keep them. Formulas are the fixed opcode list. A loop or a user-defined function is not an opcode.
- Domain text inside the structure. The server does not pre-fill `"Morning Prayer"` into the layout. A color, a size, and a radius are presentation and belong in `properties`.
- Applying those properties by name or by reflection during `Render`. `Parse` lowers them to ids and converted values. `Render` calls the generated setters.
- A public node kind for layout, slot, and motion. Those are fields and templates on the one node shape. The author does not pick a class.

## Implementation

The node has `name`, `title`, `id`, `value`, `items`, `when`, `children`, `actions`, `motions`, `properties`, and `state`. JSON omits empty fields and keeps the document shape. In C#, `Expr`, `Literal`, `Command`, and `PropertyValue` are unions. `Opcode` is a record whose name is the JSON key. A string `value` is a path. `Parse` stores its segments, and an `items` path is stored the same way. `author.city` is `author`, then `city`. A string inside an expression is a literal. `Parse` lowers a `value` or a `when` into a postfix opcode list and folds an expression with no `path` to a literal. `Parse` lowers built-in `properties` into packed records and fails on an unknown name. A name that is not a catalog primitive keeps its properties. `Render` evaluates them and passes the map to the factory. An object property stays a JSON object. A literal is converted once. An expression keeps its opcodes. `Render` calls the generated setter from the shared list. `Apply` writes those records onto a MauiReactor component. `Forge.Parse` returns a document with `version`, `components`, and `pages`. Empty maps are omitted. A document with no pages fails `Parse`. `Forge.Parse` returns the cached document when `version` is unchanged. The cache holds the opcodes and the packed properties. Screen state is not part of the cache. `Forge.Component` adds a name or replaces one. The factory receives the resolved value and the child nodes. A factory can also receive the evaluated properties. A catalog name passes an empty map and still applies its packed properties. `Forge.Render(document, page, data)` walks that page, runs `value` opcodes against the data document, and skips a node whose `when` is false, along with its children. A name in `components` expands before the registry is consulted. A registered name is not replaced by a template, so a template cannot replace a registered primitive. `items` selects an array. The children are prototypes. A picker `items` path is an array of strings, and the value selects a matching choice. The first `when` that matches builds that row, and a child with no `when` matches the rest. That row is the scope for `value`. A screen `state` object holds initial literals. A `set` action on tap writes that bag and asks the mounted component to render again. `Apply` writes the bag and renders the same document again. A path that starts with `state` reads the bag. `Parse` records the state keys each expression reads. Every catalog primitive is registered, from `vStack` and `label` through `indicatorView`. `graphicsView`, `webView`, and `hybridWebView` are not catalog primitives. An app registers one with `Forge.Component` when it owns that canvas, browser, or bridge. A `scrollView`, `vScrollView`, `hScrollView`, `border`, `contentView`, or `refreshView` with one child uses that child. Several children of those hosts sit in a `vStack`. The page entry is the body, and it is a view. Its `title` is available on `Rendered.Title`, and the host applies it to the page it already owns. When the page name is omitted and the document has one page, that page is used. Several pages and no name throw `InvalidOperationException`. `vStack`, `hStack`, `grid`, `absoluteLayout`, and `flexLayout` place every child. A `grid` with several children and no cell places them in two columns. When a child sets `gridColumn`, `gridRow`, `gridColumnSpan`, or `gridRowSpan`, the grid keeps every child's cell. `collectionView` and `carouselView` show each repeated prototype as an item. One child with no `when` repeats for every row. `label`, `button`, `image`, `imageButton`, `entry`, `editor`, `searchBar`, `checkBox`, `switch`, `slider`, `stepper`, `datePicker`, `timePicker`, `picker`, `radioButton`, and `progressBar` map the evaluated `value` onto the matching MauiReactor node. An `entry` with an `id` seeds that screen-state key from `value` when the bag does not hold it. Keystrokes write the key and do not call `Render` unless another node reads that key. A tap calls the handler passed to that render. The handler receives one intent, the current row, and the screen state. A page intent names a page in this document. `{ "action": "back" }` asks the host to go back. `{ "action": "navigate", "url": { "path": "href" } }` names another document. A string url is that address. A path is read from the tapped row. A relative url resolves against the current document first. `presentation` is the `Presentation` enum, `push` or `sheet`, when the action names one. JSON writes those names. The host chooses the transition. A missing handler throws when the tap runs. `ForgeView` reports the tap and keeps no history. A popup action is not invoked. A submit action calls the handler registered with `Forge.Submit`, passing the form name, the field snapshot, the current row, and the screen state. The snapshot is the action's `fields`, or every entry `id` on the screen. The values are the screen state for those keys. `ForgeDsl.Document`, `Define`, `Page`, and `Use` build a document. `Page` stores a named body and an optional title. Expression and command factories exist. Each built-in primitive has a `ForgeDsl` method. That method sets the document name and, where the primitive takes them, `children`, a `value` path or expression, or an `items` path. Property methods such as `TextColor`, `FontSize`, and `Padding` write `properties`. A string property is a literal, including a color, an enum name, a date, and a time. `Id` sets the node id. `Play` names a registered Reactor.Motion recipe and can set a child id, another motion to follow, and a row stagger. `Motion` appends that instruction. Motions are not played. `samples/Api` returns one document per name from `GET /components/{name}`. A catalog name shows that primitive. `badge` is a component the app registers. The version is `component-{name}`. An unknown name is a 404. `GET /navigation` returns the navigation document. Its version is `navigation`. The sample homepage lists every catalog primitive, then `badge` under Custom, then navigation examples, then command examples, then expression examples, then when examples, then template examples, then state examples, then property examples, then url examples, then form examples, then layout examples. `badge` and each catalog name come from `GET /components/{name}`. The navigation example is `GET /navigation`. Its pages are `show`, `pushed`, and `sheet`. A button calls `Navigate` with `Presentation.Push` or `Presentation.Sheet`. The host pushes that page, or presents it as a modal. `Back` pops the page, and dismisses the modal when one is open. The command example is `GET /commands`. Its version is `commands`. Its pages are `show`, `navigate`, `arrived`, `set`, `submit`, and `popup`. Buttons call `Navigate`, `Set`, `Submit`, `Popup`, and `Back`. The host pushes a page and reports a url. `Set` writes one screen-state key and the label reads it. `Submit` sends the entry to the host. `Popup` names a popup and this build does not open it. The expression example is `GET /expressions`. Its version is `expressions`. Its page is `show`. Each label is one opcode: `Eq`, `Ne`, `Lt`, `Gt`, `And`, `Or`, `Not`, `Add`, `Sub`, `Mul`, `Div`, `Concat`, `If`, and `Coalesce`. The sample data is `title` One, `other` Two, `count` 4, `limit` 10, `ready` true, `left` Good, and `right` morning. `note` is missing. The when example is `GET /when`. Its version is `when`. Its page is `show`. A false `when` hides that node and its children. The path `kind` is article, so a `when` that compares `kind` with article is shown, and a `when` that compares `kind` with audio is hidden. The rows are One with kind article, Two with kind audio, and Three with kind other. On a node with `items`, the first true `when` builds the row, a child with no `when` matches the rest, and a row that matches nothing is omitted. The template example is `GET /templates`. Its version is `templates`. Its page is `show`. `Define` stores `line` and `row`. `line` is a label of the path `title`. `row` is a `vStack` of `Use("line")` and a label of the path `note`. The page sets `items` to `rows` and its child is `Use("row")`. Inside a row, `title` and `note` come from that row. The rows are Alpha with note From the row template, and Beta with note Same template. `Define` also stores a template named `label`. `label` is a registered primitive, so that template is not used. The label on the page reads the path `title`, which is One. The state example is `GET /state`. Its version is `state`. Its page is `show`. `State` stores `ready` as the boolean false, `count` as the number 1, and `copied` as the text Empty. The labels read `state.ready`, `state.count`, and `state.copied`. `Set` writes `Not` of `state.ready`, `Add` of `state.count` and the literal 1, and the path `source`. The data document sets `source` to Copied. The property example is `GET /properties`. Its version is `properties`. Its page is `show`. `FontSize` reads the path `size`. The data document sets `size` to the number 28. `TextColor` reads the path `ink`. `ink` is the text #512BD4. `IsVisible` reads the path `state.shown`. `State` stores `shown` as the boolean true. `Set` writes `Not` of that path, so the first tap hides the label and the next tap shows it. The url example is `GET /urls`. Its version is `urls`. Its page is `show`. A row button calls `Navigate` with the path `href`. One's href is `https://example.com/one`. Two's href is `https://example.com/two`. A button calls `Navigate` with the literal `next`. That url is relative to `http://localhost:5257/urls`, so the host receives `http://localhost:5257/next`. A button calls `Navigate` with the literal `https://example.com/sheet` and `Presentation.Sheet`. The host reports the address and the presentation. It does not load the document. The form example is `GET /forms`. Its version is `forms`. Its page is `show`. `Submit` with only the form name `profile` omits the field list, so the snapshot is every entry id. The entries are `name`, `city`, and `note`, starting as Ada, Kigali, and Hello. A label id `mark` is not an entry and is left out. The `note` entry calls `Submit` on `submit` with the field `note`. Completing that entry sends only `note`. The layout example is `GET /layout`. Its version is `layout`. Its page is `show`. Four children set no cell, so the grid places them in two columns: column 0 row 0, column 1 row 0, column 0 row 1, and column 1 row 1. The next grid sets cells. Its first child is `gridColumn` 1 and `gridRow` 0. Its second is `gridColumn` 0 and `gridRow` 0. Its third is `gridColumn` 0, `gridRow` 1, and `gridColumnSpan` 2. That grid sets `columns` to `*,*` and `rows` to `Auto,Auto`. The row-span grid sets the first child to `gridColumn` 0, `gridRow` 0, and `gridRowSpan` 2, the second to `gridColumn` 1 and `gridRow` 0, and the third to `gridColumn` 1 and `gridRow` 1. `absoluteLayoutFlags` is the literal None on the first box and PositionProportional on the second. Layout bounds are a rectangle, and a rectangle is not a document property, so both boxes stay at the origin. The badge document sets `featured`, `count`, `note`, `caption`, `margin`, and `shadow`, and the app draws them. The list and the back bar use a few sizes and colors. The host theme sets the page, the navigation page, and the Lexend type. It does not set colors or sizes on the controls a document renders. A tap on a component pushes a MauiReactor content page with a back bar. That page hosts `ForgeView` at `http://localhost:5257/components/{name}`. The navigation example hosts `ForgeView` at `http://localhost:5257/navigation`. The data document is four rows, titled One through Four, choices One through Four for the picker, and an `item` with `tag` and `caption` for the badge. The sample list does not include `page`. The host applies the document title. Layout documents show tiles, rows, and columns. `ForgePhase` is a union of `Loading`, `Rendered`, and `Failed`. `Loading` is only a caller's starting phase. A render returns `Rendered` or `Failed`. `IForgeService.Render` reads a structure document and a data document. `Load` fetches the structure from a URL. The service does not keep the document, the data, or the phase. The app registers `IForgeService` with its own `HttpClient`. `ForgeView` injects that service and stores the phase, so the page does not keep a document, a data node, and an error. It keeps the screen state for the current page, and a later render uses that bag. `Url`, `Data`, and `Page` select the document. `OnTitle` receives the page title. `Loading`, `Rendered`, and `Failed` are optional views. A new `Data` value renders the structure already loaded. A new `Url` cancels the previous load.

Do these in this order. Each one is shippable on its own, and each one leaves the tests green. The numbers are the GitHub issues.

1. **[#1](https://github.com/olaboutcode/reactor-forge/issues/1) Node shape.** Replace `Bindings` with the fields in the node table, including `when`, `state`, and `properties`. JSON omits empty fields. DSL tests round-trip a label, a stack, a `textColor`, and a `when` expression object. Nothing is evaluated yet.
2. **[#2](https://github.com/olaboutcode/reactor-forge/issues/2) Document.** Add `version`, `components`, and `screens`. `Forge.Parse` returns a document. `ForgeDsl.Define`, `Screen`, and `Use` build one. The sample API returns that document.
3. **[#3](https://github.com/olaboutcode/reactor-forge/issues/3) DSL primitives.** The primitive factories already exist and only fill the node. Add `Id` and `Play`. No rendering. `On`, `Navigate`, and the other command factories already exist.
4. **[#4](https://github.com/olaboutcode/reactor-forge/issues/4) Key segments.** `Parse` splits a string `value` and `items` path on `.` and stores the segments. A test covers `author.city`. No data is read yet.
5. **[#17](https://github.com/olaboutcode/reactor-forge/issues/17) Expressions.** Lower a path or an expression object into the fixed opcode list. Fold an expression with no `path` to a literal. `when` is stored the same way and is not run yet.
6. **[#5](https://github.com/olaboutcode/reactor-forge/issues/5) Registry.** `Forge.Component` adds a name or replaces one. `Forge.Render` uses that registry and stops taking a factory dictionary. A test registers `label`, then replaces it.
7. **[#6](https://github.com/olaboutcode/reactor-forge/issues/6) Render a tree.** `Forge.Render(document, screen, data)` walks children, runs `value` opcodes, honors `when`, and passes the value and the child nodes to the factory. One test label is enough. No built-in registry yet.
8. **[#7](https://github.com/olaboutcode/reactor-forge/issues/7) Templates.** A name in `components` expands before the registry is consulted. A test renders `prayer-card` with no C# factory for that name. A template cannot replace `label`.
9. **[#8](https://github.com/olaboutcode/reactor-forge/issues/8) Collections.** `items` selects the array. One child with no `when` repeats once per element. The row is the scope for `value`.
10. **[#20](https://github.com/olaboutcode/reactor-forge/issues/20) Prototypes.** A collection's children are prototypes. The first `when` that matches builds that row. A child with no `when` matches the rest.
11. **[#18](https://github.com/olaboutcode/reactor-forge/issues/18) Screen state.** A screen `state` object holds initial literals. A `set` action writes keys. Paths that start with `state` read the bag. The cached document stays. `Parse` records which state keys each expression reads.
12. **[#16](https://github.com/olaboutcode/reactor-forge/issues/16) Property tables.** The DSL property methods already exist and only write `properties`. Generate a property id, a converter, and a direct setter for every settable property of every built-in primitive. `Parse` lowers `properties` into packed records and fails on an unknown name. A property value that is an expression keeps the opcodes from #17. `Render` applies only the records the document set, from the shared template list.
13. **[#9](https://github.com/olaboutcode/reactor-forge/issues/9) Layout primitives.** Register `page`, `vStack`, `hStack`, `grid`, and `scrollView`. Each maps children onto the matching MauiReactor node and applies the packed style.
14. **[#10](https://github.com/olaboutcode/reactor-forge/issues/10) Content primitives.** Register `label`, `button`, `image`, and `entry`. Each maps the evaluated `value` onto the matching MauiReactor node and applies the packed style. An `entry` with an `id` seeds screen state and writes keystrokes there without `Render`, unless another node reads that key.
15. **[#11](https://github.com/olaboutcode/reactor-forge/issues/11) CollectionView.** Register `collectionView` so the prototype list renders through the built-in.
16. **[#12](https://github.com/olaboutcode/reactor-forge/issues/12) Navigation.** Screen actions call `Forge.Navigate` with the screen name, the current row, and the screen state. `action: back` is the other path. `Forge.Popup` receives the popup name, the row, and the state. The sample shell performs the navigation. The app opens the popup.
17. **[#19](https://github.com/olaboutcode/reactor-forge/issues/19) Form submit.** `Forge.Submit` receives the form name, the field snapshot, the row, and the state. The snapshot is the action's `fields`, or every input `id` on the screen.
18. **[#13](https://github.com/olaboutcode/reactor-forge/issues/13) Motion.** `Forge.Motion` registers a Reactor.Motion recipe. `Render` plays each motion on the child `id` after the children exist. `after` and `stagger` are part of this issue.
19. **[#14](https://github.com/olaboutcode/reactor-forge/issues/14) Version cache.** `Forge.Parse` returns the cached document when `version` is unchanged. The cache holds opcodes and packed properties. Screen state is not part of the cache.
20. **[#15](https://github.com/olaboutcode/reactor-forge/issues/15) Sample screen.** Point `samples/Api` and `samples/Sample` at the home collection and the player screen from this document.
