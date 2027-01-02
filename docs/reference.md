# Reference

The detailed reference for the document, the builder, and the render. Start with the [README](../README.md). The short guides are [architecture](architecture.md), [getting started](getting-started.md), [document model](document-model.md), [runtime](runtime.md), [motion](motion.md), and [examples](examples/README.md).

Server-driven UI for [MauiReactor](https://github.com/adospace/reactorui-maui). The server sends a document. The app renders it from registered components.

- The document package is `Reactor.Forge.Document`.
- The server package is `Reactor.Forge.DSL`. Its builder is `ForgeDsl`, in the namespace `ReactorForge.DSL`.
- The client package is `Reactor.Forge`. Its type is `Forge`, in the namespace `ReactorForge`. The client references the document package and does not reference the DSL.
- Motion is a separate pair: `Reactor.Forge.Motion.DSL` records a Reactor.Motion recipe, and `Reactor.Forge.Motion` plays it.

The MAUI docs describe each control. This page is the field-by-field reference.

## Table of contents

- [Getting started](#getting-started)
- [Document](#document)
- [Server DSL](#server-dsl)
  - [Templates](#templates)
  - [Values](#values)
  - [If, When, and Case](#if-when-and-case)
  - [State](#state)
  - [Helpers](#helpers)
  - [Lists](#lists)
  - [Properties](#properties)
  - [Actions](#actions)
  - [Screen state](#screen-state)
- [Rendering](#rendering)
  - [Placement](#placement)
  - [Control values](#control-values)
  - [Custom components](#custom-components)
- [Motion](#motion)
- [ForgeService](#forgeservice)
- [ForgeView](#forgeview)
- [Sample](#sample)
- [Layout](#layout)
- [Building](#building)
- [License](#license)

## Getting started

Create `ForgeClient` and `ForgeServer` with the template.

```bash
dotnet new install templates
dotnet new reactor-forge
```

`ForgeClient` calls `UseReactorForge` and references `Reactor.Forge`. It registers `ConfigureClient`, `ConfigureCache` with `CacheFirst`, `ConfigureDocumentValidator`, `ConfigureTokens` with an empty map, and `ConfigureDebug` in a debug build. `ForgeServer` returns one `ForgeDsl` document and references `Reactor.Forge.DSL`. `ForgeServer` does not reference MAUI or MauiReactor.

```xml
<!-- ForgeClient -->
<PackageReference Include="Reactor.Forge" Version="0.1.0-alpha.1" />

<!-- ForgeServer -->
<PackageReference Include="Reactor.Forge.DSL" Version="0.1.0-alpha.1" />
```

`ForgeDsl` builds a document. The app hosts a `ForgeView`, which loads that document and renders one page. The structure can change on the server. The domain text stays in a second JSON document, so the layout carries paths and the data carries the words.

Serialize the document with `JsonSerializerOptions.Web` and serve that JSON. Point `ForgeView` at that address, pass the data, and handle the tap.

```csharp
// server
using System.Text.Json;
using ReactorForge.Document;
using ReactorForge.DSL;

var document = ForgeDsl.Document()
    .Page(
        "show",
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Path("title"))
                .FontSize(22)
                .TextColor("#1C1C1E"),
            ForgeDsl.Button(ForgeDsl.Lit("Open"))
                .OnTap(ForgeDsl.Navigate("detail", Presentation.Push)))
            .Spacing(12)
            .Padding(24),
        "Home");

var json = JsonSerializer.Serialize(document, JsonSerializerOptions.Web);
```

```csharp
// app
using System.Text.Json.Nodes;
using ReactorForge;

new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(JsonNode.Parse("""{ "title": "One" }""")!)
    .Page("show")
    .OnNavigation(navigation =>
    {
        if (navigation is ShowPage page)
        {
            // The host shows page.Page.
        }
    });
```

`Path("title")` reads `title` from the data document. `Lit` writes the characters `Open`. The page title `Home` is for the page the host already owns.

## Document

A document has a `version`, a `components` map, and a `pages` map. Each page has a name, an optional title, and one body node.

A node has a `name`, and it can set:

- `title`, `id`, `value`, `items`, `key`
- `case`, `default`, `when`
- `children`, `actions`, `properties`, `state`

One node shape keeps layout and lists on the same fields. Empty fields are omitted. There is no `kind` field. The host picks the page it already owns and applies the title.

- `Document` starts a document.
- `Define` stores a template.
- `Page` stores a named body and an optional title.
- `Use` places a template by name.

The writer sets `version` to the ordinal SHA-256 hex of the components and pages. That field is left out of the hash. The same structure keeps the same hex. A changed node produces a new one, and `CacheFirst` replaces the open page when it does. A payload keeps the `version` string it carries.

```csharp
// server
var document = ForgeDsl.Document()
    .Define("line", ForgeDsl.Label(ForgeDsl.Path("title")))
    .Page("show", ForgeDsl.Use("line"), "Home");
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(data)
    .Page("show")
    .OnTitle(title =>
    {
        // title is Home.
    });
```

Four shapes, each a C# union. An opcode is a record, and its name is the JSON key.

- `value` and `when` are expressions.
- `properties` are property values.
- `state` values are literals.
- An action pairs a source with a command.

`Check` walks the document on the server and throws `FormatException` before the host writes the response. `Parse` uses the same messages. The message starts with the node path, for example `pages.home.children[2].properties.fontSize: Unknown property 'fontSizee' on 'label'.`

```csharp
ForgeDsl.Check(document);
```

A path step is one of `components.<name>`, `pages.<name>`, `children[<index>]`, `properties.<name>`, `actions[<index>]`, or `value`.

The check fails for:

- An unknown property on a catalog primitive, or a property value of the wrong shape.
- An unknown opcode, a missing component name, or a blank version.
- A bad operand on `value`, `items`, `key`, or `when`. The message names the opcode.
- A collection with no row. One child is the row. Several children are cases and one last `default`.
- A prototype that sets `when`.
- `case` or `default` on a node that is not a collection child or a state branch.
- Two cases that lower to the same opcodes. The message names the items path, or `items` when the list walks an expression. A state switch names the key.
- A state switch whose value is not a path, or that sets `items`, `key`, or properties. It needs a case. A default is optional and last. A branch does not set `when`.

A name that is not a catalog primitive keeps its properties. A document with no pages throws `FormatException`. A payload that is not a JSON object throws `JsonException`.

`Parse` returns the held document when `version` is unchanged and something still holds it. It does not read the JSON again. A document nobody holds can be collected, and the next `Parse` lowers it.

- The cache holds the opcodes and the packed properties.
- Screen state stays out of the cache.
- One page and an omitted name uses that page.
- Several pages and no name throw `InvalidOperationException`. A missing page throws the same exception.
- The page title is on `Rendered.Title` when a service or a view rendered the page. `ForgeView` passes that title to `OnTitle`.

## Server DSL

`ForgeDsl` is the server builder. It fills the node. It does not render. The API project references `Reactor.Forge.DSL` and does not reference MAUI or MauiReactor. `Forge.Parse` reads the same JSON document. The shared type is `Reactor.Forge.Document`.

Each section below is one field on that node. The first snippet builds it. The second snippet is the `ForgeView` that renders it.

### Templates

A template is a named node in `components`. `Use` places it. `Render` expands that name before it consults the registry. A repeated card stays in the document. A template cannot replace a registered primitive.

`Define` stores the body. `Use` is a node whose name is the template. A template that expands itself throws `InvalidOperationException`.

```csharp
// server
var document = ForgeDsl.Document()
    .Define(
        "row",
        ForgeDsl.VStack(
            ForgeDsl.Use("line"),
            ForgeDsl.Label(ForgeDsl.Path("note"))))
    .Define("line", ForgeDsl.Label(ForgeDsl.Path("title")))
    .Page("show", ForgeDsl.Use("row"));
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(data)
    .Page("show");
```

A registered name is left as that primitive. `RegisterComponent` on the `UseReactorForge` builder adds a name or replaces one, including a built-in. See [Custom components](#custom-components).

### Values

In the document, a string `value` is a key path. `author.city` is the segment `author`, then `city`. An object is one of these opcodes:

`path`, `lit`, `eq`, `ne`, `lt`, `gt`, `and`, `or`, `not`, `add`, `sub`, `mul`, `div`, `concat`, `if`, `coalesce`, `format`, `token`, `filter`, `map`, `count`, `sum`, `min`, `max`, `contains`, `startsWith`, `endsWith`, `toLower`, `toUpper`, `trim`, `substring`, `replace`, `length`, `first`, `last`, `slice`, `indexOf`, `abs`, `round`, `clamp`.

`If` chooses one of two values. `When` and `Case` are separate calls. See [If, When, and Case](#if-when-and-case).

- `Parse` lowers the expression to opcodes and folds one with no path to a literal.
- `token` stays an opcode until `Render`. `Render` switches on those opcodes.
- There is no loop and no user-defined function, because reflection and `Expression.Compile()` break an iOS AOT publish.
- `Path` reads the data document. `Lit` writes text, a number, or a bool. A property string, such as a color, is a presentation literal. Pass an expression when that property reads data.
- A path that starts with `state` reads the screen state bag. `Parse` records the state keys each expression reads, including a key read only inside `filter`, `map`, or `count`.
- `filter` keeps the elements whose predicate is true. `map` returns one value per element. The element is the scope, and `path` reads it. `count` returns how many elements there are, or how many match a predicate. A predicate can use `and`, `or`, and `not`. `sum` totals an array of numbers. `min` returns the smallest. `max` returns the largest. A non-number fails `Render`. An empty `min` or `max` fails `Render`.
- `contains` is true when the text contains the part. `startsWith` is true when the text starts with the prefix. `endsWith` is true when the text ends with the suffix. The check is ordinal and case-sensitive. An empty part matches. A value that is not text fails `Render`.
- `toLower` and `toUpper` map text with the invariant culture. `trim` removes whitespace from both ends. `length` returns how many characters the text has. A constant that is not text fails `Check`. Data that is not text fails `Render`. A call with no path folds to a literal.
- `substring` takes text, a start, and an optional length. Both numbers are whole and start at 0. An omitted length reads through the end. A start at the end and a length of 0 is empty. A range past the end fails `Render`. `replace` replaces every ordinal match. An empty part fails. The replacement may be empty.
- `first` and `last` return one element. An empty array fails `Render`. `slice` takes an array, a start, and an optional count. Both numbers are whole and start at 0. An omitted count reads through the end. A start past the end is empty. A count above 1000 fails. `indexOf` returns the first index that matches, with the same check as `eq`, or -1. Each of these walks stops at 1000 elements.
- `abs` returns the distance from zero. `round` returns the nearest integer, and a tie rounds away from zero. `clamp` keeps a number between a low and a high. A low above the high fails. A value that is not a finite number fails. A call with no path folds to a number.
- Each walk stops at 1000 elements. One more fails `Render`, and the message names the opcode and the cap. The result is the value of that render. It is not stored in the page bag. `items` on a list is a path or an expression that evaluates to an array. A string is the path.

```csharp
// server
ForgeDsl.Label(
    ForgeDsl.If(
        ForgeDsl.Gt(ForgeDsl.Path("count"), ForgeDsl.Lit(0)),
        ForgeDsl.Path("title"),
        ForgeDsl.Lit("Empty")));
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(JsonNode.Parse("""{ "title": "One", "count": 4 }""")!)
    .Page("show");
```

`format` uses the app's current culture. The style is `FormatStyle`, and the document stores the lowercase name.

- `Date` and `Time` format text. The document stores `date` and `time`.
- `Number`, `Currency`, and `Percent` store `number`, `currency`, and `percent`. A percent treats 1 as 100%. `Currency` reads an ISO code.
- `Count` stores `count`. It picks the singular when the number is 1, and the plural for any other number.
- An unknown style fails `Parse`. There is no custom format string.

```csharp
// server
ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("price"), FormatStyle.Currency, ForgeDsl.Lit("USD")))
ForgeDsl.Label(ForgeDsl.Format(ForgeDsl.Path("days"), FormatStyle.Count, ForgeDsl.Lit("day"), ForgeDsl.Lit("days")))
```

`token` names a literal the app resolves when the node renders. The document stores the name.

- `Parse` keeps the opcode, so one document serves both appearances.
- `ConfigureTokens` passes an empty map. The comparer is ordinal. The callback returns that map. `Render` reads the name from it and converts that literal with the property's converter.
- A color, a size, or a radius is that literal. A missing name fails `Render`.
- Replacing the map and rendering again uses the new literal.
- The names are not read from the data document.

```csharp
// server
ForgeDsl.Label(ForgeDsl.Path("title"))
    .TextColor(ForgeDsl.Token("color.ink"))
    .FontSize(ForgeDsl.Token("type.body"));
```

```json
{ "token": "color.ink" }
```

```csharp
// app
builder.UseReactorForge(forge => forge.ConfigureTokens(dict =>
{
    dict["color.ink"] = "#1C1C1E";
    dict["type.body"] = "17";
    return dict;
}));
```

### If, When, and Case

`If`, `When`, and `Case` each choose a different thing. `If` chooses a value. `When` chooses whether a node is rendered. `Case` chooses which child builds one collection row.

`If` is an expression. It takes a condition, the value when that condition is true, and the value when it is false. It can sit in a label, a property, or another expression.

```csharp
ForgeDsl.Label(
    ForgeDsl.If(
        ForgeDsl.Gt(ForgeDsl.Path("count"), ForgeDsl.Lit(0)),
        ForgeDsl.Path("title"),
        ForgeDsl.Lit("Empty")));
```

`When` marks a node. It takes one expression. A false result skips that node and its children. The other nodes on the page still render. The same call hides one label or a whole stack.

```csharp
ForgeDsl.Label(ForgeDsl.Lit("Shown"))
    .When(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")));

ForgeDsl.VStack(
    ForgeDsl.Label(ForgeDsl.Lit("Child of a hidden stack")).FontSize(22))
    .When(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio")));
```

`Case` marks a collection child. The children are the case list, in order, and `Default` is last. Call `Case` on the row and pass the condition. Call `Default` on the row that covers every item the cases missed. `Default` takes no condition. The first true case builds the row. A collection child cannot set `When`.

```csharp
ForgeDsl.CollectionView(
    ForgeDsl.Path("rows"),
    ForgeDsl.Label(ForgeDsl.Path("title"))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article"))),
    ForgeDsl.Label(ForgeDsl.Path("title"))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio"))),
    ForgeDsl.Label(ForgeDsl.Path("title")).Default());
```

One child, with no `Case` and no `Default`, is the row for every item. The list rules are in [Lists](#lists).

### State

`ForgeDsl.State(path)` switches one child on a path. `Case` matches a string, a number, or a bool. `Default` matches every other value. `Default` is optional, and it is last. `Check` rejects a repeated case. A repeated case is two branches whose expressions lower to the same opcodes.

`Parse` lowers the node to a `vStack`. Each case becomes `when` of `eq` on that path. `Default` becomes `when` of `not`, over `or` when there is more than one case. The runtime has no `state` component. A missing value shows `Default`, or nothing when `Default` was omitted.

On the page, the path reads the page data. Inside a row, the same path reads that row. A path that starts with `state` reads the page bag. `State(stateKey, text)`, `State(stateKey, flag)`, or `State(stateKey, number)` on a node is the bag literal. Put that bag on the page root.

```csharp
ForgeDsl.VStack(
    ForgeDsl.State("state.mode")
        .Case("one", ForgeDsl.Label(ForgeDsl.Lit("One")))
        .Case("two", ForgeDsl.Label(ForgeDsl.Lit("Two")))
        .Default(ForgeDsl.Label(ForgeDsl.Lit("Other"))))
    .State("mode", "one");

ForgeDsl.CollectionView(
    ForgeDsl.Path("rows"),
    ForgeDsl.State("kind")
        .Case("article", ForgeDsl.Label(ForgeDsl.Path("title")))
        .Case("audio", ForgeDsl.Label(ForgeDsl.Lit("Audio")))
        .Default(ForgeDsl.Label(ForgeDsl.Lit("Other"))));
```

The worked example is [State switch](examples/state-switch.md).

### Helpers

`Tabs`, `Expandable`, `Field`, `SubmitButton`, and `Form` write catalog nodes. A host that references the DSL can write them. The document keeps those catalog names and the state switch.

`Tabs` takes a bag key and one tab or more. Each tab is a value, a caption, and the content. The helper writes an `hStack` of buttons and a state switch on `state` plus that key. A tap writes the value. The page root holds the initial literal. A repeated value throws `ArgumentException`.

`Expandable` takes a bag key, a caption, and the content. The button writes `Not` of `state` plus that key. The content is the `true` case.

`Field` writes an entry. The id and the value path are the same key. `SubmitButton` writes a button whose action is `submit`. A form name alone omits the field list. A list of names sends those keys. `Form` stacks the fields and that button.

A key that is not one identifier throws `ArgumentException`. The worked example is [Helpers](examples/helpers.md).

### Lists

`items` selects an array. See [If, When, and Case](#if-when-and-case).

- One child is the row. Several children are a case list.
- `Case` marks a conditional prototype. `Default` matches every row the cases did not.
- The cases come first and the `Default` is last. The first true case builds the row.
- That row is the scope for `value` and `case`.
- A row that matches nothing fails `Render`, and so does a null item. The message names the items path and the index. An expression is named `items`.

`items` is a path or an expression that evaluates to an array. A string is the path. `CollectionView` and `CarouselView` walk that array. A set of a state key that expression reads rebuilds the rows. A picker uses `Items` for an array of strings.

```csharp
// server
ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")));

ForgeDsl.CollectionView(
    ForgeDsl.Filter(
        ForgeDsl.Path("rows"),
        ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Path("state.query"))),
    ForgeDsl.Label(ForgeDsl.Path("title")));

ForgeDsl.CollectionView(
    ForgeDsl.Path("rows"),
    ForgeDsl.Label(ForgeDsl.Path("title"))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article"))),
    ForgeDsl.Label(ForgeDsl.Path("title"))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio"))),
    ForgeDsl.Label(ForgeDsl.Path("title")).Default());
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(JsonNode.Parse(
        """
        { "rows": [
          { "title": "One", "kind": "article" },
          { "title": "Two", "kind": "audio" },
          { "title": "Three", "kind": "other" }
        ] }
        """)!)
    .Page("show");
```

`key` names a path. `Render` evaluates it once per row, in that row's scope, and uses the string as the row identity. The same key reuses the row. A row is rebuilt when a state key it or its cases read has changed, when the version changes, and when the navigation handlers change. `CollectionView` and `CarouselView` both do this. A missing `key` keeps the row's index. A key that does not evaluate to a string fails `Render`. Two rows in one array with the same key fail `Render`, and the message names the key.

```csharp
ForgeDsl.CollectionView(ForgeDsl.Path("prayers"), ForgeDsl.Use("prayer-card")).Key(ForgeDsl.Path("id"))
```

```json
{ "name": "collectionView", "items": "prayers", "key": { "path": "id" }, "children": [ { "name": "prayer-card" } ] }
```

Inside a row, `title` is that row's title. On the page, the same path reads the page data.

### Properties

Every settable property of a catalog primitive travels under `properties`. The method name is the MAUI setter. The document key is that name in camelCase. The meaning of each setter is in the [.NET MAUI controls docs](https://learn.microsoft.com/dotnet/maui/user-interface/controls/).

The property table is generated when Reactor.Forge is compiled. `ForgeDsl` has a method for each MauiReactor setter the walk classifies. Page, window, title-bar, shell, flyout, and web-view setters are omitted. The app owns that chrome and the browser. `Navigate` and `Back` ask the host to move.

`Parse` lowers a known property to an id and a converted value. `Render` calls the generated setter. A later payload can set any property from that build. A property that was not in that build needs a new app build, because an iOS publish keeps only the setters the table calls.

#### Values

- A string is a literal, including a color, a date, and a time.
- A closed set is an enum. The document stores that enum's name. `FontAttributes.Bold` stores `Bold`.
- Flags combine with `|`. `FontAttributes.Bold | FontAttributes.Italic` stores `Bold, Italic`.
- `Colors` lists the named colors the client resolves. `TextColor(Colors.White)` stores `White`.
- A color can also be `#rgb`, `#argb`, `#rrggbb`, `#aarrggbb`, `rgb`, `rgba`, `hsl`, `hsla`, `hsv`, or `hsva`. An eight-digit hex color is `#aarrggbb`.
- Pass `Path` or another expression when the property reads data. A string argument stays a presentation literal.
- An omitted property keeps the control's own default.

#### Arguments

- `Padding`, `Margin`, and `PeekAreaInsets` take one number, a horizontal and a vertical number, or left, top, right, and bottom.
- `HStart`, `HCenter`, `HEnd`, and `HFill` write `horizontalOptions`. `VStart`, `VCenter`, `VEnd`, and `VFill` write `verticalOptions`. `Center` writes both.
- `HorizontalOptions` and `VerticalOptions` also take `LayoutOptions`.
- `Columns` and `Rows` are strings: a comma-separated list of grid lengths, such as `*,Auto,100`.
- `CornerRadius` and `StrokeCornerRadius` take one number, or four numbers in the order top left, top right, bottom left, bottom right.
- `Visual` takes `VisualMarker`: `Default` or `MatchParent`.
- `ItemDisplayBinding` takes the property name of each picker item.
- `Header`, `Footer`, and `IndicatorTemplate` take a component. `EmptyView` takes text or a component.
- `Threshold` takes a double or a uint.
- `Class`, `Style`, `ThemeKey`, `AutoSize`, and `OnColor` set those properties.
- `Value(double)` sets a slider or stepper value.
- `Value(Expr)` sets the node value. `Path` reads the data document. `Lit` writes characters.
- A formula for the value property is `Property("value", expression)`. A radio button uses that call, `Property("value", "red")` or `Property("value", expression)`, because `Value(Expr)` sets the node value and `Value(double)` sets the slider or stepper.

#### Screen reader

`ReactorForge.DSL.Semantics` sets the screen-reader properties MAUI defines and MauiReactor does not wrap. It is separate from `ForgeDsl`.

- `SemanticDescription` sets `semanticDescription`. It takes a string or an expression.
- `Heading` sets `headingLevel` to `none`, `level1`, `level2`, `level3`, `level4`, `level5`, or `level6`.

These two are attached properties, so they are outside the generated setter table. `Parse` packs them for a catalog primitive. `Render` sets `SemanticProperties.Description` and `SemanticProperties.HeadingLevel`. An unknown level fails `Parse`. A custom component receives both names in its property map.

#### Objects

- An unknown property on a catalog primitive fails `Parse`.
- `Custom` sets a property outside that table. The JSON field is `custom`. The name is camelCase. On a catalog primitive it must not be a generated property, `semanticDescription`, or `headingLevel`, and it must not also appear in `properties`.
- A name that is not a catalog primitive keeps its properties. `Custom` values are added to the map the factory reads.
- `Object` builds an object. Any other object on a catalog primitive fails `Parse`.
- Swipe view is outside the catalog.
- `LeftItems`, `RightItems`, `TopItems`, and `BottomItems` are objects a custom component reads.

The builders:

- `AbsoluteLayoutBounds` takes x, y, width, and height.
- `Shadow` takes a brush, a radius, an opacity, and an offset. The offset is `x` and `y`.
- `SafeAreaEdges` takes `SafeAreaEdges`.
  - `SafeAreaRegions` names `None`, `SoftInput`, `Container`, `Default`, and `All`. They combine with `|`.
  - `SafeAreaEdges.Container` applies one region to every edge.
  - Two arguments are the horizontal and vertical edges. Four arguments are left, top, right, and bottom.
- `StrokeDashArray` takes a comma-separated list of lengths.
- `StrokeShape` takes `new Rectangle()`, `new Ellipse()`, or `new RoundRectangle().CornerRadius(...)`.
- `Clip` takes one of these:
  - `new RectangleGeometry().Rect(x, y, width, height)`
  - `new EllipseGeometry().Center(x, y).RadiusX(radiusX).RadiusY(radiusY)`
  - `new RoundRectangleGeometry().Rect(x, y, width, height).CornerRadius(...)`
- `FormattedText` is an object of spans, in order. Each span has `text`, and can set `textColor`, `fontSize`, `fontAttributes`, and `fontFamily`.
- `ContentLayout` takes `new ButtonContentLayout(ButtonContentLayout.ImagePosition.Top, spacing)`.
- `ItemsLayout` takes one of these:
  - `new VerticalLinearItemsLayout()` or `new HorizontalLinearItemsLayout()`. A linear layout can set `itemSpacing`.
  - `new VerticalGridItemsLayout(span)` or `new HorizontalGridItemsLayout(span)`. A grid can set `horizontalItemSpacing` and `verticalItemSpacing`.
- `ItemsSource` and `SelectedItems` take a comma-separated list, or a path whose value is an array of text or numbers.
- `SelectedItem` and `CurrentItem` take text or a number.

```csharp
// server
using ReactorForge.DSL.Semantics;

ForgeDsl.Label(ForgeDsl.Path("title"))
    .FontSize(ForgeDsl.Path("size"))
    .TextColor(Colors.White)
    .Padding(24)
    .HStart()
    .Heading(HeadingLevel.Level1);

ForgeDsl.Button(ForgeDsl.Lit("Close"))
    .SemanticDescription(ForgeDsl.Lit("Closes this page"));

ForgeDsl.Switch(ForgeDsl.Path("ready"))
    .OnColor("#512BD4");

ForgeDsl.Slider(ForgeDsl.Path("volume"))
    .Value(0.4);

ForgeDsl.BoxView()
    .AbsoluteLayoutBounds(12, 16, 180, 100)
    .Shadow("#000000", 12, 0.16, 0, 6);

ForgeDsl.Border()
    .StrokeShape(new RoundRectangle().CornerRadius(8))
    .StrokeDashArray(4, 2);

ForgeDsl.BoxView()
    .CornerRadius(8, 4, 2, 0)
    .Visual(VisualMarker.Default);

ForgeDsl.Picker(ForgeDsl.Path("city"))
    .ItemDisplayBinding("name");

ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("name")))
    .Header(ForgeDsl.Label(ForgeDsl.Lit("Cities")));

ForgeDsl.Label(ForgeDsl.Path("title"))
    .FormattedText(ForgeDsl.Object()
        .Set("name", ForgeDsl.Object().Set("text", "Ada").Set("fontAttributes", "Bold")))
    .FontAttributes(FontAttributes.Bold | FontAttributes.Italic);

ForgeDsl.VStack()
    .SafeAreaEdges(new SafeAreaEdges(SafeAreaRegions.None, SafeAreaRegions.Container, SafeAreaRegions.SoftInput | SafeAreaRegions.Container, SafeAreaRegions.All));

ForgeDsl.Component("badge")
    .Value(ForgeDsl.Path("item.tag"))
    .Custom("caption", ForgeDsl.Lit("New"))
    .Margin(24, 8)
    .Custom(
        "shadow",
        ForgeDsl.Object()
            .Set("brush", "#000000")
            .Set("radius", 12)
            .Set("opacity", 0.16)
            .Set(
                "offset",
                ForgeDsl.Object()
                    .Set("x", 0)
                    .Set("y", 6)));
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(data)
    .Page("show");
```

`Render` writes the packed records onto the MauiReactor component. A custom component receives the evaluated map. See [Custom components](#custom-components).

### Actions

`OnTap` listens for a tap. `OnSubmit` listens for a submit. `On` listens for another event name. The command is `Navigate`, `Back`, `Set`, `Toggle`, `Increment`, `Submit`, `Popup`, or `Intent`. `OnNavigation` receives a request to show a page, open a url, or go back. The app owns every page and the back stack. The host chooses the transition.

- A source of `tap` is a tap. A missing source is a tap. `OnTap` writes `tap`.
- `OnSubmit` writes `submit`. An entry completion uses `submit`.
- `On` writes its event name. `On("tap")` calls `OnTap`. `On("submit")` calls `OnSubmit`.
- Forge runs `tap` and `submit`. Another name stays on the action.
- A button and an image button use their click. Any other view uses a tap.
- A missing navigation handler throws `InvalidOperationException` when a navigate or a back action runs.
- `ForgeView` reports that navigation and keeps no history.

`Navigate(string)` names a page in this document.

- `presentation` is `Presentation.Push` or `Presentation.Sheet` when the action names one.
- JSON writes `push` or `sheet`.
- The server type is `ReactorForge.Document.Presentation`. The host receives `ReactorForge.Presentation`.

```csharp
// server
ForgeDsl.Button(ForgeDsl.Lit("Open"))
    .OnTap(ForgeDsl.Navigate("detail", Presentation.Push));
```

`Navigate(Expr)` names another document.

- A string url is that address. A path is read from the tapped row.
- A relative url resolves against the current document first. `http://localhost:5257/urls` and `next` resolve to `http://localhost:5257/next`.
- A relative url with no document address throws `FormatException`.

```csharp
// server
ForgeDsl.Button(ForgeDsl.Lit("Next"))
    .OnTap(ForgeDsl.Navigate(ForgeDsl.Path("href"), Presentation.Sheet));
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/urls")
    .Data(data)
    .Page("show")
    .OnNavigation(navigation =>
    {
        if (navigation is ShowPage page)
        {
            // page.Page, page.Row, page.State, page.Presentation.
        }
        else if (navigation is OpenUrl open)
        {
            // open.Url is already resolved.
        }
        else if (navigation is GoBack)
        {
            // The host pops its own stack.
        }
    });
```

`Back` asks the host to go back.

```csharp
// server
ForgeDsl.Button(ForgeDsl.Lit("Back"))
    .OnTap(ForgeDsl.Back());
```

`Submit` calls the handler registered with `Forge.Submit`. The handler receives the form name, the field snapshot, the current row, and the screen state.

- The snapshot is the action's `fields`, or every entry `id` this render shows. A false `when` leaves that id out.
- The values are the screen state for those keys.
- A form name alone omits the field list. A list of names sends those keys. An empty list sends an empty snapshot.
- A submit with no handler throws `InvalidOperationException`.

```csharp
// server
ForgeDsl.Button(ForgeDsl.Lit("Save"))
    .OnSubmit(ForgeDsl.Submit("profile", "name", "city"));
```

```csharp
// app
Forge.Submit((form, fields, row, state) =>
{
    var name = fields["name"];
});
```

```csharp
// server
ForgeDsl.Button(ForgeDsl.Lit("Menu"))
    .OnTap(ForgeDsl.Popup("menu"));
```

A popup action calls `OnIntent` with `ShowPopup`.

- The view does not open the popup.
- A missing handler throws `InvalidOperationException` when that action runs.
- `set` still writes the screen state. `submit` still calls `Forge.Submit`.

`Intent` calls `OnIntent` with `NamedIntent`.

- The value is optional. A path is read from the tapped row.
- The view does not perform the call.
- A missing handler throws `InvalidOperationException` when that action runs.

```csharp
// server
ForgeDsl.Button(ForgeDsl.Lit("Share"))
    .OnTap(ForgeDsl.Intent("share", ForgeDsl.Path("url")));
```

```json
{ "action": "intent", "intent": { "name": "share", "value": { "path": "url" } } }
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(data)
    .Page("show")
    .OnIntent(intent =>
    {
        if (intent is ShowPopup popup)
        {
            // popup.Name, popup.Row, popup.State.
        }
        else if (intent is NamedIntent named)
        {
            // named.Name, named.Value, named.Row, named.State.
        }
    });
```

### Screen state

Forge keeps only a small per-page bag of literals for purely local values. It is not a state manager.

A page can hold initial literals under `state`. `State(stateKey, text)`, `State(stateKey, flag)`, or `State(stateKey, number)` on the page root is what `ScreenState.From` copies. `ForgeDsl.State(path)` is the switch in [State](#state).

- A value is a string, a number, or a bool. An object, an array, or null is rejected.
- A key is one identifier. A dot is rejected. The bag stays at or under 4 KB. The count is the UTF-8 size of each key and its value. Every entry id counts.
- `State(stateKey, text)`, `State(stateKey, flag)`, or `State(stateKey, number)` records the type from the value. A string is `string`, a bool is `bool`, and an int or a double is `number`. JSON writes `{ "type": "number", "value": 0 }`. A JSON literal with no `type` stays untyped. `Check` rejects a value of another type, including a `set` whose value is already a literal.
- `Check` and `Parse` reject a `state` entry that breaks these rules. A `set`, a `toggle`, an `increment`, or an entry write that breaks them fails at render.
- A path that starts with `state` reads that bag.
- A `set` action writes one key. `Toggle` flips a bool. A missing key starts at false, so the first toggle stores true. `Increment` adds a step, which defaults to 1. A missing key starts at 0. JSON writes `"increment": "count"` for 1, and `{ "key": "count", "by": 2 }` otherwise. An `entry` with an `id` uses that id as a key.
- `triggers` on the page root maps a key to one `set`, `toggle`, or `increment`. It runs when that key's value changes. The initial copy does not run it. Writing the same value does not run it. The trigger's own writes do not run further triggers. A navigate, a popup, an intent, a submit, or a back action fails `Check` with `A trigger stays in the document.`
- An entry seeds that key from `value` when the value is a literal and the bag does not hold the key. A missing value stores nothing. An empty string is a literal. A field this render shows is in a submit that names no fields.
- Keystrokes write the key and render again only when another node reads that key.
- The lowered document stays cached while something holds it. The bag lives with the render, so a counter or a field can change while the structure stays put.
- `Set`, `Toggle`, and `Increment` write the bag on tap, and the mounted view renders again.
- `Forge.Apply` writes that same command and returns the rendered tree when the caller renders by hand. An unchanged node is the same `VisualNode`.
- An editor id is the node id. Replacing `entry` on that builder skips the seed and the keystrokes.
- Changing the page builds a new bag. A new version of that page merges the bag and does not run triggers. A new url drops it. Disposing the view drops it. Forge does not cache or persist the bag. Domain values stay in the data document.

```csharp
// server
ForgeDsl.ScrollView(
    ForgeDsl.VStack(
        ForgeDsl.Label(ForgeDsl.Path("state.count")),
        ForgeDsl.Entry(ForgeDsl.Path("name"))
            .Id("name"),
        ForgeDsl.Button(ForgeDsl.Lit("Add"))
            .OnTap(
                ForgeDsl.Set(
                    "count",
                    ForgeDsl.Add(ForgeDsl.Path("state.count"), ForgeDsl.Lit(1))))))
    .State("count", 1);

ForgeDsl.VStack(
        ForgeDsl.Label(ForgeDsl.Path("state.count")),
        ForgeDsl.Button(ForgeDsl.Lit("Toggle"))
            .OnTap(ForgeDsl.Toggle("open")))
    .State("count", 0)
    .State("open", false)
    .Trigger("open", ForgeDsl.Increment("count"));
```

```json
"state": { "count": { "type": "number", "value": 0 }, "open": { "type": "bool", "value": false } },
"triggers": { "open": { "increment": "count" } }
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(data)
    .Page("show");
```

`ForgeView` keeps this bag for the current page and passes it when it renders. `Forge.Render` starts from the initial literals when the caller does not pass a bag.

## Rendering

`Forge.Parse` reads the JSON. `Forge.Render` walks one page and returns a `VisualNode`. The registered names are:

- Layout: `vStack`, `hStack`, `grid`, `scrollView`, `vScrollView`, `hScrollView`, `border`, `contentView`, `absoluteLayout`, `flexLayout`, `refreshView`.
- Lists: `collectionView`, `carouselView`.
- Content: `label`, `button`, `image`, `imageButton`, `entry`, `editor`, `searchBar`, `checkBox`, `switch`, `slider`, `stepper`, `datePicker`, `timePicker`, `picker`, `radioButton`, `progressBar`, `boxView`, `activityIndicator`, `indicatorView`.

`Parse` does the conversion once and keeps it while something holds that `version`. `Render` switches on opcodes and calls the generated setters for the properties the document set. A data-only update reuses each unchanged node, so the same data on the next render keeps that `VisualNode`. A list keeps a row whose content did not change, and it does not clear the item list. A row is also rebuilt when a state key it or its cases read has changed, when the version changes, and when the navigation handlers change. A new version builds a new tree.

Host a `ForgeView` at the document URL. Pass the data and the page name.

- `OnNavigation` receives a request to show a page, open a url, or go back.
- The view keeps the screen state for that page.
- A name in `components` expands first.
- A false `when` skips that node and its children.

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(data)
    .Page("show")
    .OnNavigation(navigation =>
    {
        if (navigation is ShowPage page)
        {
            // The host shows page.Page.
        }
        else if (navigation is OpenUrl open)
        {
            // open.Url is already resolved.
        }
        else if (navigation is GoBack)
        {
            // The host pops its own stack.
        }
    });
```

`graphicsView`, `webView`, and `hybridWebView` are not catalog primitives. `RegisterComponent` on the `UseReactorForge` builder adds one when the app owns that canvas, browser, or bridge.

### Placement

A layout primitive places its children on the matching MauiReactor node. A collection shows each repeated prototype as an item. The document names the layout. A few hosts accept one child in MAUI, so several children need a stack. A grid with no cells still needs a place for each child.

- `vStack`, `hStack`, `grid`, `absoluteLayout`, and `flexLayout` place every child.
- A `scrollView`, `vScrollView`, `hScrollView`, `border`, `contentView`, or `refreshView` with one child uses that child. Several children of one of those hosts sit in a `vStack`.
- A refresh view hosts its child. A pull does not call an action.
- A `grid` with several children and no cell places them in two columns. A child that was built again takes the cell its index implies.
- When a child sets `gridColumn`, `gridRow`, `gridColumnSpan`, or `gridRowSpan` in the document, the grid keeps every child's cell.
- `Columns` and `Rows` replace the tracks.

```csharp
// server
ForgeDsl.Grid(
    ForgeDsl.BoxView().Color("#512BD4").GridColumn(1).GridRow(0),
    ForgeDsl.BoxView().Color("#DFD8F7").GridColumn(0).GridRow(0))
    .Columns("*,*")
    .Rows("Auto,Auto");
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(data)
    .Page("show");
```

`collectionView` and `carouselView` show each repeated prototype as an item. `AbsoluteLayoutBounds` places a child of `absoluteLayout`. A child that sets no bounds stays at the origin.

### Control values

The node `value` is written onto the matching control after the factory returns it. The document stays one shape. The path is evaluated, then the built-in maps that JSON value onto the control.

- `label`, `button`, `entry`, `editor`, `searchBar`, and `radioButton` use the text.
- `checkBox` and `switch` use a bool.
- `slider`, `stepper`, and `progressBar` use a number.
- `image` and `imageButton` use a picture. A string that ends in `.svg` or `.svgz` is drawn to a bitmap, because the platform decoder does not paint SVG. Any other string that contains `://` is a URI, and any other string is a file. An empty image-button source leaves the button with no source.
- A picker `items` path is an array of strings. A new array replaces the choices. The value selects a matching choice and is also the title.
- A date picker reads a date from its `date` property. A time picker reads a time from its `time` property. The node `value` sets that date or time when the evaluated JSON is already a date or a time.

```csharp
// server
ForgeDsl.DatePicker(ForgeDsl.Path("due"))
    .Date("2026-12-07");

ForgeDsl.Image(ForgeDsl.Path("photo"));
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(JsonNode.Parse("""{ "photo": "https://example.com/one.png" }""")!)
    .Page("show");
```

### Custom components

A custom component is a name the app draws. `RegisterComponent` on the `UseReactorForge` builder adds a factory for that name, or replaces one.

- A `ComponentPropertiesFactory` receives `value`, `children`, and `properties`.
- A `ComponentFactory` receives `value` and `children` and drops the map.
- The catalog covers the primitives. A badge, a canvas, a browser, or a bridge is a custom component.
- A catalog name still applies its packed properties. The factory receives the custom map, which is empty when the node sets none.
- A name that is not a catalog primitive receives its properties and its custom properties.
- Register the factory before render.
- A replacement for `entry` does not seed screen state or record keystrokes.

```csharp
// app
builder.UseReactorForge(forge => forge.RegisterComponent("badge", Draw));

static VisualNode Draw(
    JsonNode? value,
    IReadOnlyList<VisualNode> children,
    IReadOnlyDictionary<string, JsonNode?> properties)
{
    var tag = value is JsonValue text && text.TryGetValue<string>(out var title) ? title : "";
    var caption = properties.TryGetValue("caption", out var found)
        && found is JsonValue cap
        && cap.TryGetValue<string>(out var written)
        ? written
        : tag;
    return new MauiReactor.Label().Text(caption);
}

new ForgeView()
    .Url("http://localhost:5257/home")
    .Data(data)
    .Page("show");
```

The server side of that badge is the `Object` property in [Properties](#properties).

## Motion

Motion is optional. `Reactor.Forge` and `Reactor.Forge.DSL` do not read or play one.

### Playback

- The app registers the client with `UseReactorForge`.
- `ConfigureMotion` on that callback installs playback, so a later `Forge.Parse` keeps a `motions` array.
- Motion documents are written with `ForgeMotionDsl.Write`. An app that skips it leaves the array unread.
- `ForgeView` uses `Forge.Parse`, so `ConfigureMotion` runs before that view loads.
- `Forge.Render` builds each recipe with `Motion.Define` or `Motion.Timeline` and binds it with `BindMotion`. A reused node is not bound again. A reused child still satisfies a parent target. A node built again binds and stays stopped.
- Binding does not start playback. The page still receives only the visual.

### The player

- `ForgeMotion.OnBind` receives the `MotionPlayer` when the view loads. The first argument is the motion `id`, or null when the recipe has none.
- Call `Forward`, `Reverse`, `Pause`, `Reset`, or `Resume` on that player.
- A button can carry a `player` object with one call: `forward`, `reverse`, `pause`, `reset`, or `resume`. The value is that id. The tap looks the player up.
- A tap before the view loads does nothing.
- `Forward` on a finished player does nothing until `Reset`.

### The recipe

A motion is one recipe.

- `id` on that object names its `MotionPlayer`. A beat `id` is a different name.
- `target` is the child `id` `Bind` uses as the view name. When `target` is omitted, the recipe binds to the node that carries it.
- `timeline` calls `Motion.Timeline`. Without it, `steps` run through `Motion.Define`.
- On an empty timeline, `duration` and `easing` are the defaults for beats that did not set their own.
- That object can also carry `delay`, `repeat`, `yoyo`, `rate`, `reduceMotion`, `stagger`, `colorSpace` (`hsv` or `rgb`), `perspective`, `spring`, `springVelocity`, and `pose`.
- A timeline whose object contains `steps` and an optional `id` is the first beat, `Timeline(configure, id)`. Later `withDuration` and `withEasing` calls then apply to every beat that did not set its own.

### Steps

`steps` keeps call order. Each step has one key, and that key is the Reactor.Motion method.

- Show and hide: `fadeIn`, `fadeOut`, `slideIn`, `slideOut`, `scaleIn`, `scaleOut`, `opacity`.
- Move: `translate`, `translateX`, `translateY`, `anchorX`, `anchorY`, `scale`, `scaleX`, `scaleY`, `rotate`, `rotateX`, `rotateY`, `perspective`.
- Timing: `withDuration`, `withDelay`, `withEasing`, `withRate`, `withReduceMotion`, `repeat`, `yoyo`, `stagger`.
- Sequence: `then`, `add`, `and`.
- Spring and pose: `withSpring`, `settle`, `withPose`, `fromPlace`, `withColorSpace`.
- Tracks: `path`, `backgroundColor`, `width`, `height`, `widthToContent`, `heightToContent`, `cornerRadius`, `keyframes`.

The values:

- A numeric track is a number, `{ "from", "to" }`, or an array of `{ "at", "value", "easing" }` stops.
- `withEasing` is a built-in name or `{ "cubicBezier": [x1, y1, x2, y2] }`. The names are `linear`, `sinIn`, `sinOut`, `sinInOut`, `cubicIn`, `cubicOut`, `cubicInOut`, `bounceIn`, `bounceOut`, `springIn`, and `springOut`.
- `stagger` is `Motion.Stagger`: step, origin (`start`, `center`, `end`), and an optional grid.
- `spring` is `default`, `snappy`, `gentle`, or `{ "stiffness", "damping", "mass" }`.
- `path` is an SVG `d` string.
- `then` and `add` place beats. A beat `target` is a view name or a bind index, and `id` names the beat. `Then(motion, "box")` sets the beat id. The view name is `target`.
- An unknown key fails in `Reactor.Forge.Motion.DSL`. A missing child id fails the render.

### Outside the document

- `Transform`, `OnBeat`, and the other recipe callbacks are not document calls.
- `Property` needs a bindable property, so it is not a call either.
- Drag, pinch, press, scrub, enter and exit, in view, and collection stay in the app.
- `SvgPath.Parse` stays in the app. The document stores the `d` string on `path`.

### Writing it

- Call `Motion` on the instance the document stores, after a page title or any other `with`. A later `with` drops the attachment.
- The same rule applies to `OnTap` for a player call.
- `ForgeMotionDsl.Write` emits the `motions` array and the `player` object, and sets `version` from that JSON.
- The core serializer leaves both out. Its `version` is the hash of the components and pages.
- A document with no motions has the same hex either way. A changed motion changes the hex `Write` returns.

```csharp
// server
using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

var card = ForgeDsl.VStack(
        ForgeDsl.Label(ForgeDsl.Path("title")).Id("title"),
        ForgeDsl.Label(ForgeDsl.Path("note")).Id("note"))
    .Motion(
        ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(280).WithDelay(80)).Target("title"),
        ForgeMotionDsl.Timeline(duration: 280, easing: "cubicOut", delay: 300)
            .Add(ForgeMotionDsl.Define(motion => motion.FadeIn().SlideIn(SlideFrom.Left, 48)), id: "intro")
            .Then(ForgeMotionDsl.Define(motion => motion.Scale(1, 1.12).WithDuration(200)), "pulse")
            .Target("note"));

var json = ForgeMotionDsl.Write(ForgeDsl.Document().Page("show", card));
```

```csharp
// app
using System.Text.Json.Nodes;
using Reactor.Motion;
using ReactorForge;
using ReactorForge.Motion;

MotionPlayer? player;
ForgeMotion.OnBind((id, bound) =>
{
    if (id == "intro")
    {
        player = bound;
    }
});

builder.UseReactorForge(c => c.ConfigureMotion());
var document = Forge.Parse(json);
var visual = Forge.Render(document, "show", JsonNode.Parse("""{ "title": "One", "note": "Two" }""")!);
player?.Forward();
```

A document button passes that player. `OnTap` is the last call on the button.

```csharp
var intro = ForgeMotionDsl.Player("intro", ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(280)));
var page = ForgeDsl.VStack(
    ForgeDsl.Label(ForgeDsl.Path("title")).Motion(intro),
    ForgeDsl.Button(ForgeDsl.Lit("Play")).OnTap(ForgeMotionDsl.Forward(intro)),
    ForgeDsl.Button(ForgeDsl.Lit("Reverse")).OnTap(ForgeMotionDsl.Reverse(intro)),
    ForgeDsl.Button(ForgeDsl.Lit("Reset")).OnTap(ForgeMotionDsl.Reset(intro)));
```

```json
{ "name": "button", "value": "Play", "player": { "forward": "intro" } }
```

## ForgeService

`IForgeService` returns one page of a structure document. `ForgeService` is the implementation. A call returns `ForgeLoaded` or `Failed`. `ForgeLoaded` carries the structure JSON, the lowered document, and the title. `ForgeView` renders that document. A host that wants a visual calls `Forge.Render` with the returned document and the data node.

- `Render` uses JSON the caller already has.
- It also accepts a callback that returns the data document, and that call returns a `Task`. The service awaits the callback. The node is not drawn.
- A callback that returns null still returns the document. `ForgeView` renders that page against an empty object.
- A cancelled call throws `OperationCanceledException`. Any other exception from the callback becomes `Failed`.
- `Load` fetches the structure from a URL. The data node is not drawn.

`UseReactorForge` registers one `IForgeService` singleton.

- It creates the `HttpClient` with a timeout of 10 seconds and passes it to `ForgeService`.
- `ConfigureClient` overrides that client, or sets the base address and the default headers.
- The service does not dispose the client. A message handler is supplied by constructing `ForgeService` directly.
- The service does not keep the data or the phase, and it does not build a visual. A `ConfigureCache` configuration keeps the structure JSON.
- `Loading` is only a caller's starting phase. `Rendered` is the visual the view stores.

```csharp
// app
builder.UseReactorForge(forge => forge.ConfigureClient(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.BaseAddress = new Uri("http://localhost:5257/");
}));
```

```csharp
// app
ForgePhase phase = service.Render(
    json,
    data,
    page: "show",
    documentUrl: "http://localhost:5257/home");

if (phase is ForgeLoaded loaded)
{
    var body = Forge.Render(
        loaded.Document,
        "show",
        data,
        documentUrl: "http://localhost:5257/home",
        onNavigation: navigation =>
        {
            if (navigation is ShowPage page)
            {
            }
        });
    var title = loaded.Title;
}
else if (phase is Failed failed)
{
    var message = failed.Message;
}
```

```csharp
// app
ForgePhase fetched = await service.Render(
    json,
    token => LoadData(token),
    page: "show",
    cancellation: stopping);
```

```csharp
// app
ForgePhase loaded = await service.Load(
    "http://localhost:5257/catalog/label",
    data,
    page: "show",
    cancellation: cancellation);
```

`ForgeView` renders with an empty object when data is omitted. A relative url on a tap resolves against that load url when the view renders.

- A cancelled load throws `OperationCanceledException`.
- `HttpRequestException` and `TaskCanceledException` become `Failed`.
- `JsonException`, `FormatException`, and `InvalidOperationException` become `Failed`. An unknown page is that failure, with `No page is named '<name>'.`
- An empty page is `ForgeLoaded`. `ForgeView` turns it into `Failed` with `The page is empty.`

## Document cache

`ConfigureCache` on `UseReactorForge` keeps the structure JSON for a scope and a URL. `ForgeFileCacheStore` also keeps one lowered file beside that JSON. A custom store keeps only the JSON it writes. The data document and the screen state stay out of that store. `Forge.Parse` returns the lowered document while something still holds that `version`.

```csharp
// app
builder.UseReactorForge(forge => forge.ConfigureCache(fc => fc
    .Policy(ForgeCachePolicy.CacheFirst(TimeSpan.FromHours(1)))
    .Scope(userId)
    .Store(services => services.GetRequiredService<SqliteForgeCacheStore>())));
```

`Policy`, `Scope`, and `Store` return the same `ForgeCache`. A later `ConfigureCache` call replaces the earlier one.

- `None` fetches and leaves the store unread. This is the start.
- `NetworkFirst` fetches, writes a body that parses and is accepted, and renders a fresh stored body when the request fails or times out.
- `CacheFirst` renders a fresh stored body before the request returns, then fetches. The view updates when `version` changes. A data node that arrives during the fetch is drawn when the fetch finishes.
- `CacheOnly` renders the stored body and sends no request. A missing body is `Failed` with `A stored document is missing.`
- A version change keeps the scroll offset, focus, and carousel index of a node that still has the same id.
- A failed fetch leaves the stored body on screen, including an expired one. A data node that arrived during that fetch is the node on screen. A missing body stays on `Loading` until the fetch finishes.

`maxAge` is optional. A null age stays fresh until a newer body arrives or the app clears that entry. A negative age is rejected.

`Scope` is the app's label for whose copy of a URL is stored.

- The default is an empty string.
- `ClearAsync(null)` removes every label. `ClearAsync(scope)` removes one.

`Store` takes an `IForgeCacheStore`, or a delegate the service calls when it is created. The service does not dispose the store.

- A policy other than `None` with no store uses `ForgeFileCacheStore` under the MAUI cache directory, in a `reactor-forge` folder.
- The folder name is the ordinal SHA-256 of the scope. The file name is the ordinal SHA-256 of the URL.
- The file is the timestamp the service passed, then the structure JSON.
- The lowered sibling is `{hash}.lowered`. It is the document after `Parse`, stamped with this build's property catalog.
- The lowered file is written when the service returns a page the validator accepted. A rejected body does not replace a good file.
- A new `version`, a catalog stamp from another build, or a value that cannot be restored deletes that sibling and lowers the JSON once.
- `Remove` deletes the JSON and the sibling. `Clear` deletes the directory.
- A body that fails `Parse` is removed.

`new ForgeService(client)` keeps no store.

An app that uses SQLite implements `IForgeCacheStore`. The key is the scope and the URL. The sample does this with `SqliteForgeCacheStore` in the app data directory. Its policy is `CacheFirst`.

```sql
CREATE TABLE IF NOT EXISTS ForgeDocument (
    Scope TEXT NOT NULL,
    Url TEXT NOT NULL,
    Json TEXT NOT NULL,
    StoredAt TEXT NOT NULL,
    PRIMARY KEY (Scope, Url)
);
```

A screen passes a policy to `Load` or to `ForgeView`. The store and the scope stay on the builder.

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/catalog/label")
    .Cache(ForgeCachePolicy.CacheOnly());
```

The screen-state bag for a page that the user edits lives on `ForgeView`.

## Document validation

`ConfigureDocumentValidator` on `UseReactorForge` runs after `Parse` and before the page is returned.

- The hook receives the raw JSON, the parsed document, and the call's cancellation token.
- It returns `bool` or `ValueTask<bool>`.
- `false` is `Failed` with the message `The document was rejected.` and nothing is drawn.
- A later call replaces the earlier one. When the hook is absent, load and render are unchanged.

```csharp
// app
builder.UseReactorForge(forge => forge.ConfigureDocumentValidator((json, document, cancellation) =>
    json.Contains("\"version\"", StringComparison.Ordinal)));
```

`Load` checks a fetched body and a stored body. A rejected body is not stored. `Forge.Parse` and `Forge.Render` do not call the hook.

The template registers the hook and accepts every document. The sample host signs every document response that carries a `version`.

- It takes the SHA-256 of that JSON, with `signature` removed, and signs the digest with ECDSA P-256.
- The signature is a `signature` property on the same object. `Parse` does not read it.
- The app verifies the signature and rejects a body that does not match.
- `GET /async/data` has no `version`, so that data document is left unsigned.
- The key pair is a sample key for this host.

## Debug hook

`ConfigureDebug` on `UseReactorForge` sets one callback. It is off until the app sets it. A later call replaces the earlier one. A null callback builds no event. There is no counter.

```csharp
// app
builder.UseReactorForge(forge => forge.ConfigureDebug(debug =>
{
    // debug.Kind, debug.Reason, debug.Path, debug.Message, debug.Error, debug.Place, debug.Cleared
}));
```

- `ParseCacheHit` and `ParseCacheMiss` carry the `version` in `Path`. A hit is a `Parse` of a version something still holds. Opening a URL from `ForgeFileCacheStore` reads the lowered file and does not parse.
- `RenderStarted` carries a `Reason`. Several flags can combine. `VersionUnchanged` builds no tree.
- `RenderFailed` carries the message and the exception when one was thrown. `Failed` is that message. A stored page that stays up stays `Rendered`.
- `PositionRestored` carries the node `id` and `Scroll`, `Focus`, or `Carousel`.
- `LocalLiteralsCleared` carries `Url`, `CachePolicy`, `Page`, or `Dispose`. It is skipped when neither table exists.

How to read a re-render or a failure is in [Runtime](runtime.md#reading-a-failure-or-a-re-render). The sample writes one debug line in a debug build. The template writes the event. A release build of either leaves the hook off.

## ForgeView

`ForgeView` is a MauiReactor component. It injects `IForgeService`, loads `Url`, and stores the phase. The service returns the document. The view renders it on the UI thread. A cache paint still renders the stored body. An empty page is `Failed` with `The page is empty.` A host with no dispatcher runs that render inline. A load that is no longer current does not publish and does not report the title.

- It keeps the lowered document it is showing, and the screen state for the current page. A later render uses that bag. Changing the page builds a new bag. A new version of that page merges the bag and does not run triggers. A new url drops it. Disposing the view drops it.
- One update builds the tree once. A later render with no new input returns that tree.
- A version change keeps the scroll offset, focus, and carousel index of a node that still has the same id.
- The view reports a navigation through `OnNavigation` and a popup or a named intent through `OnIntent`.
- It keeps no history, so the host owns the back stack.

A new `Data` value renders the structure already loaded and keeps that page's screen state. `Data` also accepts a callback that returns the data document.

- The view stays on `Loading` until the callback completes, then renders with that node.
- A new `DataKey`, and a new `Url`, cancel the one still running. A new delegate with the same key does not cancel and does not reload. A missing key does not reload when the delegate changes.
- A cancelled callback does not become `Failed`. Any other exception from the callback becomes `Failed`. A later `Data` node, a new `DataKey`, and `Refresh` leave that phase.
- With no structure yet, that node or key starts a load. A structure already held renders the new `Data` node with `DataChanged` and does not fetch. A new `DataKey` on that failed page starts a load.
- `Refresh` cancels the load still running and fetches. The rendered tree stays until that load publishes. A failed message stays until that publish. A second failure replaces the message.
- A callback that returns null renders against an empty object.
- The view awaits the callback and passes that node to `Load`. A new `Url`, and a new `Cache`, cancel the previous load.

Set `Url`, `Data`, `DataKey`, `Page`, and `Cache`.

- `Cache` selects the policy for this view. The store and the scope stay on the builder.
- `OnNavigation` receives a request to show a page, open a url, or go back.
- `OnIntent` receives a popup or a named intent.
- `OnTitle` receives the page title, or null when the phase is not `Rendered`.
- `Loading`, `Rendered`, and `Failed` are optional views.
- A blank url fails with `A document URL is required.`

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/catalog/label")
    .Data(data)
    .Page("show")
    .OnNavigation(navigation =>
    {
        if (navigation is ShowPage page)
        {
        }
        else if (navigation is OpenUrl open)
        {
        }
        else if (navigation is GoBack)
        {
        }
    })
    .OnTitle(title => { })
    .Loading(() => new MauiReactor.Label().Text("Loading"))
    .Rendered(node => node)
    .Failed(message => new MauiReactor.Label().Text(message));
```

```csharp
// app
new ForgeView()
    .Url("http://localhost:5257/async")
    .DataKey("async")
    .Data(async cancellation =>
    {
        var body = await client.GetStringAsync("http://localhost:5257/async/data", cancellation);
        return JsonNode.Parse(body);
    })
    .Page("show");
```

Changing `Page` builds a bag for that page. The view renders again when `Data`, `Page`, `OnNavigation`, or `OnIntent` changes and a structure is already loaded. A new `DataKey` for that page renders again and keeps the screen state. A new delegate with the same key does not.

## Sample

`samples/Server` is an ASP.NET Core host. It returns a document and signs it, as described in [Document validation](#document-validation). `samples/ClientApp` is a MauiReactor app.

- It rejects a document whose signature does not verify, and nothing is drawn.
- A tap pushes a content page with a back bar. The page scrolls, and it hosts `ForgeView`.
- Each screen shows a behavior the library already has.
- The host applies the document title. The host theme sets the page, the navigation page, and the Lexend type. Code examples use JetBrains Mono.
- The token screen resolves a color, a size, and a radius from the app map.

The API listens on `http://localhost:5257` and `https://localhost:7293`. It does not return MauiReactor nodes. The Android emulator reaches that listener at `http://10.0.2.2:5257`, and the sample uses that address on Android.

Each example is its own document. The route is `GET /{group}/{id}`. The file is under `samples/Server/Forge/{Group}`, and the page is under `samples/ClientApp/Components/{Group}`.

- Under the note, the page shows the DSL definition and the app call, formatted as C#.
- An example that reads a data document shows that JSON between them, in the same kind of box. The key screen shows the open document and the later document.
- A code box scrolls sideways, and a line stays on one row.
- Navigation, templates, state, urls, forms, and helpers each open one page, and that page stacks its examples.
- A group with four or more examples opens a list, and a row in the list opens the example. The catalog is that list.

The routes:

- Catalog: `v-stack`, `h-stack`, `grid`, `scroll-view`, `v-scroll-view`, `h-scroll-view`, `border`, `content-view`, `absolute-layout`, `flex-layout`, `refresh-view`, `collection-view`, `key`, `carousel-view`, `label`, `button`, `image`, `image-button`, `entry`, `editor`, `search-bar`, `check-box`, `switch`, `slider`, `stepper`, `date-picker`, `time-picker`, `picker`, `radio-button`, `progress-bar`, `box-view`, `activity-indicator`, `indicator-view`.
- Navigation: `push`, `sheet`.
- Commands: `navigate`, `set`, `submit`, `popup`, `intent`, `back`.
- Expressions: the opcodes from `eq` through `div`, then `bounds`, then `concat`, `contains`, `starts-with`, `ends-with`, `text`, `match`, and `search`, then `if`, `coalesce`, `format`, and `token`, then `filter`, `map`, `count`, `sum`, `min`, `max`, and `slice`, plus `filter-and`, `filter-or`, and `filter-not`.
- When: `shown`, `hidden`, `hidden-stack`, `matched`, `default`, `page-switch`, `row-switch`.
- Templates: `rows`, `primitive`.
- State: `boolean`, `number`, `path`.
- Properties: `font-size`, `text-color`, `is-visible`, `corner-radius`, `picker`, `collection`, `empty`, `indicator`, `stroke`, `clip`, `content-layout`, `items-layout`, `safe-area`, `heading`.
- Urls: `path`, `relative`, `sheet`.
- Forms: `every-field`, `completed`.
- Helpers: `tabs`, `expandable`, `form`.
- Layout: `no-cells`, `column-span`, `row-span`, `flags`.

`page-switch` reads `state.mode`. It starts at one. The buttons write one, two, and other. `row-switch` reads `kind` on each row. One is article, Two is audio, and Three is other. `tabs` reads `state.section`. It starts at one. The buttons write one and two. `expandable` reads `state.open`. It starts closed. The button writes Not of that path. `form` shows name and city. Save submits profile.

`filter` keeps the rows whose `kind` is `article`. A `collectionView` walks that filter and draws each title. `map` reads `title` on every row. The result is the strings One, Two, and Three, and the app registers `lines` to draw each string. `count` shows every row, the article rows, and the rows whose `kind` matches `state.query`. The entry writes that key. `sum` totals `amounts`. `min` of `amounts` reads 1. `max` reads 3. `filter-and` keeps rows whose `kind` is `article` and whose `posted` flag is true. A `collectionView` walks that filter, then the screen counts the rows and reads the min and max `score`. `filter-or` keeps `audio` or a `score` above 30. `filter-not` keeps the rows that are not posted. Each of those screens walks its filter the same way. `contains` is true when `title` contains `n`. `starts-with` is true when `title` starts with `On`. `ends-with` is true when `title` ends with `ne`. `title` is `One`. `match` keeps titles with `and`, `or`, and `not`. A `collectionView` walks each filter. Three starts with `T` and contains `h`. One and Two end with `o` or start with `O`. Two does not contain `e`. `search` is an entry. It writes `state.query`. A `collectionView` walks the `filter` of titles that contain that text, and `count` uses the same check. An empty query matches every title. `text` reads `title` as two spaces, Hello, and two spaces. `toLower` reads `  hello  `. `toUpper` reads `  HELLO  `. `trim` reads Hello. `length` reads 9. `substring` from 2 for 5 reads Hello. `replace` of `l` with `L` reads `  HeLLo  `. `slice` reads `amounts` and `rows`. `first` is 1. `last` is 3. `indexOf` of 2 is 1. The collection draws Two and Three. `bounds` reads `delta` -2.5 and `score` 7. `abs` is 2.5. `round` is -3. `clamp` from 0 to 5 is 5.

`badge` and `indicator` live under `samples/Server/Forge/CustomComponents` and `samples/ClientApp/Components/CustomComponents`.

- `badge` is `GET /badge`. The document sets `featured`, `count`, `note`, `caption`, `margin`, and `shadow`.
- `indicator` is `GET /indicator`. The `UseReactorForge` callback registers both names. The value is `models`, and the data document supplies the four slides. One image dot marks the selected slide.

Motion is one route per recipe, `GET /motion/fade-in` and the rest, under `samples/Server/Forge/Motion`.

- Each file is one recipe, written with `ForgeMotionDsl.Write`.
- The sample calls `ConfigureMotion` through `UseReactorForge` before the first parse. The document client times out after 10 seconds.
- The Motion row opens `MotionHome`, then one page per recipe, under `samples/ClientApp/Components/Motion`. Each page is a `ForgeView`.
- A recipe document defines the player and the Play, Reverse, and Reset buttons. A finished Play does nothing until Reset.
- On bind calls `OnBind` and `Forward`. Its label starts at Waiting and reads Bound.

Async is the one document `GET /async`, under `samples/Server/Forge/Async`.

- `GET /async/data` is the data document for that page.
- The sample passes it to `Data` as a callback, and the view stays on Loading until the callback returns.
- The snippet keys that callback with `DataKey`. A new lambda with the same key does not load again.
- The Async row opens that page.

KeepPosition is the one document `GET /keep-position`, under `samples/Server/Forge/KeepPosition`.

- The first response is the caption One, and the sample stores it. Opening the screen again shows that copy at once.
- The next response waits eight seconds, then the caption switches between One and Two.
- The collection id is `list`, the entry id is `name`, and the carousel id is `pages`.
- The sample passes a data document of sixteen titles to `Data`. The KeepPosition row opens that page.

The homepage lists Catalog, then `badge` and `indicator` under Custom, then Navigation, Commands, Expressions, When, Templates, State, Properties, Urls, Forms, Helpers, Layout, Motion, Async, and KeepPosition.

The catalog pages that read data show the slice that page uses:

- The collection and the carousel show four rows, titled One through Four.
- The picker shows choices One through Four.
- The badge shows an `item` with `tag` and `caption`.

The app owns the page and the back stack.

- A navigation button calls `Navigate` with `Presentation.Push` or `Presentation.Sheet`. The host pushes that page, or presents it as a modal.
- `Back` pops the page, and dismisses the modal when one is open.
- A url navigate is reported and is not loaded.
- `Popup` names a popup. The host is told, and this build does not open it.
- `Intent` names a call. Share reads `url` from the row. Copy has no value. The host is told, and this build does not perform the call.

## Layout

The repository has five packable libraries, a generator, a preview tool, a `dotnet new` template, two samples, and five test projects.

- The document package holds the shared shape.
- The DSL builds documents without MAUI.
- The client renders them and does not reference the DSL.
- The motion packages are optional.
- Sample apps do not get a test project. The template is not a test project.

| Path | Role |
|---|---|
| `src/ReactorForge.Document` | Packable document. Assembly `Reactor.Forge.Document`. No MAUI and no builder. |
| `src/ReactorForge.DSL` | Packable server DSL. Assembly `Reactor.Forge.DSL`. References the document package. |
| `src/ReactorForge` | Packable MAUI client. Assembly `Reactor.Forge`. References the document package. |
| `src/ReactorForge.Motion.DSL` | Packable motion DSL. Assembly `Reactor.Forge.Motion.DSL`. References the document package. |
| `src/ReactorForge.Motion` | Packable motion client. Assembly `Reactor.Forge.Motion`. References the `Reactor.Motion` package. |
| `templates` | `dotnet new reactor-forge`. `ForgeClient` and `ForgeServer`. Not a package. |
| `src/ReactorForge.Generators` | Build tool. Emits property ids when the client compiles. Not a package. |
| `src/ReactorForge.CLI` | Preview tool. Assembly `Reactor.Forge.CLI`. Checks a document and evaluates it. Not a package. |
| `samples/ClientApp` | MauiReactor sample app. |
| `samples/Server` | ASP.NET Core host. Uses the DSL. Not a package. |
| `tests/ReactorForge.DSL.Tests` | xUnit tests for the DSL. `net11.0`. |
| `tests/ReactorForge.Motion.DSL.Tests` | xUnit tests for the motion DSL. `net11.0`. |
| `tests/ReactorForge.Tests` | xUnit tests for the MAUI client. `net11.0`. |
| `tests/ReactorForge.Motion.Tests` | xUnit tests for the motion client. `net11.0`. |
| `tests/ReactorForge.CLI.Tests` | xUnit tests for the preview tool. `net11.0`. |
| `ReactorForge.slnx` | Solution. |
| `Directory.Packages.props` | Central package versions. |

## Building

The libraries target `net11.0`.

- DSL tests need the .NET 11 SDK.
- Client tests also need the MAUI workload.
- The preview tool tests build `Reactor.Forge`, so they need the MAUI workload.
- `Reactor.Forge.Document`, `Reactor.Forge.DSL`, and `Reactor.Forge.Motion.DSL` do not reference MAUI, so the DSL test projects run without the workload.
- `Reactor.Forge.Motion` references the `Reactor.Motion` package.

```bash
dotnet workload install maui
dotnet test tests/ReactorForge.DSL.Tests/ReactorForge.DSL.Tests.csproj -c Release --nologo
dotnet test tests/ReactorForge.Motion.DSL.Tests/ReactorForge.Motion.DSL.Tests.csproj -c Release --nologo
dotnet test tests/ReactorForge.Tests/ReactorForge.Tests.csproj -c Release -f net11.0 --nologo
dotnet test tests/ReactorForge.Motion.Tests/ReactorForge.Motion.Tests.csproj -c Release -f net11.0 --nologo
dotnet test tests/ReactorForge.CLI.Tests/ReactorForge.CLI.Tests.csproj -c Release --nologo
dotnet run --project samples/Server
```

## License

MIT. See [LICENSE](../LICENSE).
