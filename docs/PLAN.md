# Reactor.Forge

Server-driven UI for .NET MAUI and MauiReactor. The server sends a layout. The app assembles it from registered components. Feature flags and copy changes ship by changing the payload, not by submitting a new build.

The structure carries no domain data. A second JSON document carries the data. `Forge.Render` binds one to the other while it builds the MauiReactor tree.

Composition is the point. A screen is primitives inside primitives. A card is a template of those same primitives. Forge registers the MauiReactor primitive set itself, so an app writes only the components it invented and the primitives it wants to replace.

Date: 2026-12-04.

## Packages

| Project | Namespace | Call |
|---|---|---|
| `src/ReactorForge.Document` | `ReactorForge.Document` | The document both sides share. |
| `src/ReactorForge.DSL` | `ReactorForge.DSL` | `ForgeDsl` builds the document on the server. |
| `src/ReactorForge` | `ReactorForge` | `Forge` parses and renders it on the client. |

`Forge` is a static type, in the same way Reactor.Motion exposes `Motion`. `ForgeDsl` is the server builder. The client and the DSL reference the document package. The MAUI client does not reference the DSL. The ASP.NET host does not reference the MAUI client. Both sides share the document shape.

`samples/Server` is the local host. It is not a package.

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
        {
          "target": "title",
          "steps": [
            { "fadeIn": true },
            { "withDuration": 280 },
            { "withDelay": 80 }
          ]
        }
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

In the document, a string `value` or `items` is a key path into that JSON. It is not text and not a C# property path. The DSL writes that path with `Path` and characters with `Lit`.

- `author.city` means: index `author`, then index `city`.
- The current row is the scope, so `title` reads the row's title.
- A nested list gives the inner row the name `item` and keeps the outer row's name.
- An object in `value` is an expression, defined below.
- A path whose first segment is `state` reads the screen state bag instead of the row.

`Parse` splits each key once and stores the segments on the node. `Render` walks a `JsonNode` with those segments. It does not call `GetProperty`, and it does not compile expression trees. Both of those break an iOS AOT publish. Dictionary and `JsonNode` indexing do not.

- A built-in `label` turns the resolved value into `Label(...)`, applies the packed style, and attaches the node's `actions`.
- A built-in `vStack` does the same with its children.
- An override receives that same packed style. `Apply` writes every property the document set.
- A typed custom leaf deserializes its own properties with the app's `JsonSerializerContext`. That is the AOT-safe serializer. Forge never learns the `Prayer` type.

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
| `motions` | Reactor.Motion recipes. Each entry is a `target`, an optional `timeline`, and an ordered `steps` list of calls. |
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

The generator runs when Reactor.Forge is compiled. It is not part of a payload change.

- A shipped app already contains every setter the generator saw. The server can change a color, a size, a radius, the tree, or a motion recipe the document can describe, without a new build.
- A later app build is only for a primitive or a property that did not exist in that binary, or for behavior that stays in code: the shell, drag, pinch, scrub, audio, auth.

`Parse` pays the conversion cost. That generator emits, for each primitive, a property id, a converter, and a direct applier. `textColor` becomes a `Color`. `fontSize` becomes a `double`. A thickness or a corner radius becomes that struct. An enum name becomes the enum. A `path` stores key segments instead of a converted value. Each property the document actually sets is one record: the id, and either the converted value or the path. Unset properties are absent. The converted values live in typed buffers, so a `Color` is not boxed. The version cache stores those records. The color string is parsed once.

`Render` switches on the id and calls the generated setter. It does not look up a property name, and it does not reflect. A label that sets `textColor` does not also assign font size, padding, or opacity. A collection row does not copy the records. Every row reads the one list on the template. Only expressions are evaluated per row. A property that folded to a literal at `Parse` is not read again.

An unknown property name fails at `Parse`.

`Label(Path("title")).TextColor("#FFFFFF").FontSize(22).CornerRadius(12)` writes `properties`. It does not build a `VisualNode`. The client generator does not emit those methods again.

## Expressions

On a node, a string `value` or `items` is a key path. Inside a formula, a string is a literal and an object is an opcode. The DSL writes a path with `Path` and characters with `Lit`. `Parse` lowers either form into a flat opcode list. `Render` switches on those opcodes against the current row and the screen state. It does not compile a C# expression, and it does not reflect.

```json
{ "concat": [ { "path": "author.city" }, ", ", { "path": "author.country" } ] }
{ "if": [ { "eq": [ { "path": "kind" }, "audio" ] }, "Audio", "Article" ] }
```

The opcode set is fixed: `path`, `lit`, `eq`, `ne`, `lt`, `gt`, `and`, `or`, `not`, `add`, `sub`, `mul`, `div`, `concat`, `if`, `coalesce`, `format`, `token`, `filter`, `map`, `count`, `sum`, `min`, `max`, `contains`, `startsWith`, `endsWith`, `toLower`, `toUpper`, `trim`, `substring`, `replace`, `length`, `first`, `last`, `slice`, `indexOf`, `abs`, `round`, `clamp`.

- An expression with no `path` folds to a literal at `Parse`.
- `token` stays an opcode, and the app resolves the name when the node renders.
- The version cache stores the opcodes.
- A new formula in a payload uses this set and needs no app build. A new opcode does.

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
ForgeDsl.CollectionView(ForgeDsl.Path("feed"),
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

- A string is that address. A path is read from the tapped row.
- A relative url resolves against the current document. The row is the next page's data.
- A page name renders a page in the current document. `presentation` is `push` or `sheet`.
- The host performs it. `ForgeView` reports the tap and keeps no history.

## Motion

This target belongs to `Reactor.Forge.Motion` and `Reactor.Forge.Motion.DSL`. `Reactor.Forge` and `Reactor.Forge.DSL` do not carry it.

A motion is a Reactor.Motion recipe on the node. The document stores the calls.

- A `timeline` is replayed with `Motion.Timeline`. The other recipes are replayed with `Motion.Define`.
- The client binds the result with `BindMotion` and does not start playback.
- `id` on the motion names the `MotionPlayer`. `ForgeMotion.OnBind` receives that player when the view loads.
- A button `player` object calls `forward`, `reverse`, `pause`, `reset`, or `resume` on that id.
- The page still only receives the `VisualNode` from `Forge.Render`.
- `target` is the child `id` passed to bind as the view name. When it is omitted, the recipe binds to the node that carries the motion.
- `steps` keeps call order. The step key is the method: `fadeIn`, `opacity`, `withDuration`, `withSpring`, `path`, `backgroundColor`, `width`, `cornerRadius`, `keyframes`, `then`, `add`, `and`, and the other track, timing, and paint methods `Reactor.Motion` exposes as data.
- An empty `timeline` carries the beat defaults: `duration`, `easing`, `delay`, `repeat`, `yoyo`, `rate`, `reduceMotion`, `stagger`, `colorSpace`, `perspective`, `spring`, `springVelocity`, `pose`.
- A `timeline` with `steps` is the first beat. `then` and `add` place the later beats.
- `Transform`, `OnBeat`, and the other callbacks are not calls. Drag, pinch, press, and scrub stay in the app.

```json
{
  "target": "title",
  "steps": [
    { "fadeIn": true },
    { "withDuration": 280 },
    { "withDelay": 80 }
  ]
}
```

```csharp
ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(280).WithDelay(80)).Target("title");
```

## Server DSL

`ForgeDsl` is how the ASP.NET host builds the document above. The host returns that document. It does not return MauiReactor nodes.

```csharp
ForgeDsl.Define("prayer-card",
    ForgeDsl.VStack(
        ForgeDsl.Label(ForgeDsl.Path("title")).Id("title").FontSize(22).TextColor("#FFFFFF"),
        ForgeDsl.Label(ForgeDsl.Path("author.city")).FontSize(14).TextColor("#9CA3AF"))
    .OnTap(ForgeDsl.Navigate("player"))
    .Motion(ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(280)).Target("title")));

ForgeDsl.Screen("home",
    ForgeDsl.CollectionView(ForgeDsl.Path("prayers"), ForgeDsl.Use("prayer-card")));
```

Each MauiReactor primitive has a matching `ForgeDsl` method, and each of its setters has a `ForgeDsl` method. `Define` stores a template. `Use` places it.

## What this design refuses

- Reflection over app types, and `Expression.Compile()`, because iOS AOT cannot keep them. Formulas are the fixed opcode list. A loop or a user-defined function is not an opcode.
- Domain text inside the structure. The server does not pre-fill `"Morning Prayer"` into the layout. A color, a size, and a radius are presentation and belong in `properties`.
- Applying those properties by name or by reflection during `Render`. `Parse` lowers them to ids and converted values. `Render` calls the generated setters.
- A public node kind for layout, slot, and motion. Those are fields and templates on the one node shape. The author does not pick a class.

## Implementation

The landed code has:

- One node, a document of `version`, `components`, and `pages`, expression opcodes, screen state, packed catalog properties, the catalog from `vStack` and `label` through `indicatorView`, navigation intents, and form submit.
- `graphicsView`, `webView`, and `hybridWebView` are outside the catalog.
- `ForgeView` reports navigation through `OnNavigation`, keeps no history, and keeps the screen state for the current page.
- That bag is local literals: a string, a number, or a bool, one identifier per key, at or under 4 KB. `State` records the type from the value. Toggle flips a bool. Increment adds a number. A trigger on a key runs one set, toggle, or increment when that key changes. It is not a state manager. A new page builds a new bag. A new version of that page merges the bag and does not run triggers. Disposing the view drops it. Forge does not cache or persist it.
- A popup action calls `OnIntent`, and the view does not open the popup. An `intent` action calls `OnIntent` with the name, the evaluated value, the row, and the screen state. The view does not perform the call.
- `OnTap` and `OnSubmit` listen for tap and submit. `On("tap")` calls `OnTap`, and `On("submit")` calls `OnSubmit`. `On` also records another event name. JSON writes `tap`, `submit`, or that name. A missing source is a tap. Forge runs tap and submit.
- The core libraries have no motion API. `Reactor.Forge.Motion.DSL` records Reactor.Motion calls and reads and writes the `motions` array. `Reactor.Forge.Motion` replays a recipe through `Motion.Define` or `Motion.Timeline`, binds it with `BindMotion`, and leaves the `MotionPlayer` stopped until the app or a button calls it.
- The sample homepage lists the catalog, then `badge` and `indicator`, then navigation, commands, expressions, when, templates, state, properties, urls, forms, helpers, layout, and motion, then the async data example, then the KeepPosition example.
- Navigation, templates, state, urls, forms, and helpers each stack their examples on one page. The catalog, commands, expressions, when, properties, layout, and motion each open a list, and a row opens one example. The files for a group live in one directory. Badge and indicator live under CustomComponents.
- The host theme sets the page, the navigation page, and the Lexend type.
- `Load` can keep the structure JSON in a store chosen with `ConfigureCache`. The modes are `None`, `NetworkFirst`, `CacheFirst`, and `CacheOnly`. The sample keeps those documents in SQLite. `ForgeFileCacheStore` also keeps one lowered file beside that JSON.
- One update builds the tree once. A data-only update reuses each unchanged node. A new version builds a new tree. An unchanged node is the same `VisualNode` and is not bound again. `Parse` keeps the lowered document while something holds that version. A list keeps a row whose content did not change, and it does not clear the item list. A row is also rebuilt when a state key it or its cases read has changed, when the version changes, and when the navigation handlers change.
- The writer sets `version` to the ordinal SHA-256 of the document JSON, with that field left out of the hash. `ForgeDsl.Check` walks a document and throws before the host writes the response. The message names the node, and `Parse` uses the same messages.
- `Reactor.Forge.CLI` checks a JSON document or a C# snippet, prints that JSON, and evaluates paths and opcodes against a data file.
- A version change keeps the scroll offset, focus, and carousel index of a node that still has the same id.
- `format` is an opcode for a date, a time, a number, a currency, a percent, and a count. `token` names a literal the app resolves when the node renders.
- `filter`, `map`, `count`, `sum`, `min`, and `max` walk an array and stop at 1000 elements. The element is the scope. The result is not stored in the page bag. `items` is a path or an expression that evaluates to an array. A string is the path.
- `contains`, `startsWith`, and `endsWith` compare text. The check is ordinal and case-sensitive. An empty part matches. A value that is not text fails `Render`.
- `toLower`, `toUpper`, `trim`, `substring`, `replace`, and `length` read text. `first`, `last`, `slice`, and `indexOf` read an array and stop at 1000 elements. `abs`, `round`, and `clamp` read numbers. A call with no path folds to a literal.
- One collection child is the row. Several children are cases and one default. The first true case builds the row, and the default matches the rest. A row that matches nothing fails Render.
- `ForgeDsl.State(path)` switches children on a path. `Parse` lowers that node to a `vStack` of `when` nodes. `Check` requires unique cases. A default is optional and last.
- `ForgeDsl.Tabs`, `Expandable`, `Field`, `SubmitButton`, and `Form` write catalog nodes and a state switch. The document has no extra node name for them.
- A collection can name a key path. Render evaluates it once per row, and the same key reuses that row.
- A catalog primitive can set `semanticDescription` and `headingLevel`. The builder is `ReactorForge.DSL.Semantics`. Render sets the screen-reader description and heading level. An unknown heading level fails Parse.
- `Custom` sets a property outside the generated table. The name is camelCase and must not collide with a generated property of that primitive. A catalog factory receives that map. Packed properties still use the generated setters.
- The client references `Reactor.Forge.Document` and does not reference `Reactor.Forge.DSL`.
- `dotnet new reactor-forge` creates `ForgeClient`, which calls `UseReactorForge`, and `ForgeServer`, which returns one `ForgeDsl` document. The client registers `ConfigureClient`, `ConfigureCache` with `CacheFirst`, `ConfigureDocumentValidator`, `ConfigureTokens` with an empty map, and `ConfigureDebug` in a debug build. It does not reference `Reactor.Forge.Motion`.
- `ConfigureDocumentValidator` can reject a document before `Load` or `Render` draws it. A missing hook leaves that behavior unchanged. The sample signs each document with ECDSA P-256 over the SHA-256 of that JSON, and the app rejects a body that does not verify. The template registers the hook and accepts every document.
- `ConfigureDebug` sets one optional callback for parse hits and misses, render reasons, failures, restored places, and cleared bags. It stays off until the app sets it. A re-render is `RenderStarted` and its reason. A failure is `RenderFailed`, and `Failed` stays that display string. The sample writes one line per event in a debug build. The template writes the event in a debug build.

The behavior is in `docs/reference.md` and the guides under `docs/`.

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
18. **[#13](https://github.com/olaboutcode/reactor-forge/issues/13) Motion.** The core libraries have no motion API. `Reactor.Forge.Motion.DSL` records Reactor.Motion calls on the node, including `Timeline`, springs, keyframes, path, color, size, and corner radius. `Reactor.Forge.Motion` references the `Reactor.Motion` package, replays a recipe through `Motion.Define` or `Motion.Timeline`, and binds it to the child `id` after the children exist. A motion `id` names the `MotionPlayer`. `OnBind` receives that player when the view loads. A button `player` call is `forward`, `reverse`, `pause`, `reset`, or `resume`. `BindMotion` does not start playback. Drag, pinch, press, scrub, and the recipe callbacks stay in the app.
19. **[#14](https://github.com/olaboutcode/reactor-forge/issues/14) Version cache.** `Forge.Parse` returns the cached document when `version` is unchanged. The cache holds opcodes and packed properties. Screen state is not part of the cache.
20. **[#15](https://github.com/olaboutcode/reactor-forge/issues/15) Sample screen.** Point `samples/Server` and `samples/ClientApp` at the home collection and the player screen from this document.
