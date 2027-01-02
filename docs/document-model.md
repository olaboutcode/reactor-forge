# Document model

A document has a `version`, a `components` map, and a `pages` map. Each page has a name, an optional title, and one body node. `Document` starts it. `Define` stores a template. `Page` stores a named body and an optional title. `Use` places a template by name.

The writer sets `version` to the ordinal SHA-256 hex of the components and pages. That field is left out of the hash. The same structure keeps the same hex. A changed node produces a new one.

## Node shape

One node shape. Fields the node does not use are omitted. There is no `kind` field.

A node has a `name`, and it can set `title`, `id`, `value`, `items`, `key`, `case`, `default`, `when`, `children`, `actions`, `properties`, `state`, and `triggers`. Layout and lists are fields on that node. Motion is not one of them. The motion packages add a `motions` array when the server writes the document with `ForgeMotionDsl.Write`.

`value` and `when` are expressions. `properties` are property values. `state` values are literals. A typed key is an object with `type` and `value`. `triggers` maps a key to one `set`, `toggle`, or `increment`. An action pairs a source with a command.

`Check` walks the document on the server and throws `FormatException` before the host writes the response. `Parse` uses the same messages. The message starts with the node path. The rules and the path steps are in the [reference](reference.md#document).

## Templates

A template is a named node in `components`. `Render` expands that name before it consults the registry. A repeated card stays in the document. A template cannot replace a registered primitive. A template that expands itself throws `InvalidOperationException`.

```csharp
var document = ForgeDsl.Document()
    .Define("line", ForgeDsl.Label(ForgeDsl.Path("title")))
    .Page("show", ForgeDsl.Use("line"), "Home");
```

A name the app invented is a custom component, not a template. The app registers it with `RegisterComponent` on `UseReactorForge`. See [Custom properties](#custom-properties).

## Lists, cases, and Default

`items` selects an array. A string is a path. An object is an expression, and the list walks the array that expression returns. A set of a state key that expression reads rebuilds the rows. `CollectionView` and `CarouselView` take that value and the children. A picker uses `Items` for an array of strings, which is not a prototype list.

One child, with no `Case` and no `Default`, is the row for every item.

```csharp
ForgeDsl.CollectionView(ForgeDsl.Path("rows"), ForgeDsl.Label(ForgeDsl.Path("title")));

ForgeDsl.CollectionView(
    ForgeDsl.Filter(
        ForgeDsl.Path("rows"),
        ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Path("state.query"))),
    ForgeDsl.Label(ForgeDsl.Path("title")));
```

Several children are a case list.

- Call `Case` on the row and pass the condition. Call `Default` on the last child. `Default` takes no condition.
- The first true case builds the row. `Default` builds every row the cases missed.
- A row that matches nothing fails `Render`, and so does a null item. The message names the items path and the index. An expression is named `items`.

```csharp
ForgeDsl.CollectionView(
    ForgeDsl.Path("rows"),
    ForgeDsl.Label(ForgeDsl.Path("title"))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article"))),
    ForgeDsl.Label(ForgeDsl.Path("title"))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio"))),
    ForgeDsl.Label(ForgeDsl.Path("title")).Default());
```

A case list has these rules:

- One `Default`, and it is last. A `Default` with no `Case` fails.
- An empty collection fails because it needs a row.
- A prototype does not set `When`.
- `Case` and `Default` on a node that is not a collection child fail.

`key` names a path. `Render` evaluates it once per row and reuses the row with that string. A missing key keeps the index. The worked example is [List with cases](examples/list-cases.md). `If`, `When`, and `Case` are three different choices. The side-by-side is in the [reference](reference.md#if-when-and-case).

## State switch

`ForgeDsl.State(path)` builds a node named `state`. `value` is that path. Each `Case` stores `eq` of the path and a literal on the child. `Default` sets `default` on the last child. The fields are the same `case` and `default` a collection child uses. `Parse` rewrites the node to a `vStack` and moves each case onto `when` before render.

- A case is required. A default is optional, and it is last.
- Two cases that lower to the same opcodes fail `Check`. The message names the key.
- A branch does not set `when`. The switch does not set `items`, `key`, or properties.
- A value that is not a path fails `Check`.
- A node named `state` with no value, no branch, and no properties stays that name. A template can use it.

On the page, the key reads the page data. Inside a row, it reads the row. A key that starts with `state` reads the page bag. The worked example is [State switch](examples/state-switch.md).

`Tabs`, `Expandable`, `Field`, and `Form` are DSL helpers. They write catalog nodes and a state switch. The worked example is [Helpers](examples/helpers.md).

## Expressions

An object value is an opcode. The list is fixed:

`path`, `lit`, `eq`, `ne`, `lt`, `gt`, `and`, `or`, `not`, `add`, `sub`, `mul`, `div`, `concat`, `if`, `coalesce`, `format`, `token`, `filter`, `map`, `count`, `sum`, `min`, `max`, `contains`, `startsWith`, `endsWith`, `toLower`, `toUpper`, `trim`, `substring`, `replace`, `length`, `first`, `last`, `slice`, `indexOf`, `abs`, `round`, `clamp`.

`Parse` lowers the object to opcodes and folds one with no path to a literal. `token` stays an opcode until `Render`. `Render` switches on those opcodes. A path that starts with `state` reads the screen state bag. `Parse` records the state keys each expression reads.

`If` chooses a value. It takes a condition, the value when that condition is true, and the value when it is false.

```csharp
ForgeDsl.Label(
    ForgeDsl.If(
        ForgeDsl.Gt(ForgeDsl.Path("count"), ForgeDsl.Lit(0)),
        ForgeDsl.Path("title"),
        ForgeDsl.Lit("Empty")));
```

`When` chooses whether a node is rendered. A false result skips that node and its children.

`format` uses the app's current culture. The styles are `Date`, `Time`, `Number`, `Currency`, `Percent`, and `Count`. There is no custom format string. `token` names a literal the app resolves from the map the `ConfigureTokens` callback returns. The names are not read from the data document. Tokens are in [runtime](runtime.md#tokens).

`filter`, `map`, `count`, `sum`, `min`, and `max` walk an array. The element is the scope for `filter` and `map`, and for `count` when a predicate is passed. `path` reads that element. A path that starts with `state` still reads the page bag. `and`, `or`, and `not` are predicates like any other opcode. `sum` totals numbers. `min` returns the smallest. `max` returns the largest. A non-number fails `Render`. An empty `min` or `max` fails `Render`. Each walk stops at 1000 elements. One more fails `Render`, and the message names the opcode and the cap. The array is the value of that render. It is not stored in the page bag. `items` on a list is a path or an expression that evaluates to an array. A string is the path.

`contains`, `startsWith`, and `endsWith` compare text. The check is ordinal and case-sensitive. An empty part matches. A value that is not text fails `Render`. A call with no path folds to a bool.

`toLower` and `toUpper` map text with the invariant culture. `trim` removes whitespace from both ends. `length` returns how many characters the text has. `substring` takes a start and an optional length. Both numbers are whole and start at 0. An omitted length reads through the end. A range past the end fails `Render`. `replace` replaces every ordinal match. An empty part fails `Check`. A constant that is not text fails `Check`. Data that is not text fails `Render`. A call with no path folds to a literal.

`first` and `last` return one element. An empty array fails `Render`. `slice` takes a start and an optional count. Both numbers are whole and start at 0. An omitted count reads through the end. A start past the end is empty. A count above 1000 fails. `indexOf` returns the first index that matches, with the same check as `eq`, or -1. Each of these walks stops at 1000 elements. `abs` returns the distance from zero. `round` returns the nearest integer, and a tie rounds away from zero. `clamp` keeps a number between a low and a high. A low above the high fails. A value that is not a finite number fails. A call with no path folds to a number.

```csharp
ForgeDsl.Label(ForgeDsl.Count(
    ForgeDsl.Path("rows"),
    ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Path("state.query"))));
```

> **Expressiveness ceiling**
>
> Reactor.Forge expressions are a fixed opcode list. `filter`, `map`, `count`, `sum`, `min`, and `max` walk an array and stop at 1000 elements.
>
> There is no loop and no user-defined function.
>
> Grouping and multi-step logic stay on the server, or in a custom component. A walk past 1000 elements fails render.

Reflection and `Expression.Compile()` break an iOS AOT publish, so a new opcode needs a new app build and a formula inside this list does not.

## Local literals

`Path` reads the data document. `Label(Path("title"))` reads `title` from the current row.

`Lit` writes a presentation literal into the structure: the characters Open, a number, or a bool. Use it for a caption that is part of the layout. Domain text stays in the data document. The structure holds the path.

A color, a size, and a radius are presentation. A string passed to a property method is that literal. Pass an `Expr` when the property follows a path. An omitted property keeps the control's own default.

Screen state is the other local store. Forge keeps only a small per-page bag of literals for purely local values. It is not a state manager.

- A value is a string, a number, or a bool. An object, an array, or null is rejected. A key is one identifier. The bag stays at or under 4 KB. Every entry id counts.
- `State` records the type from the value. A string is `string`, a bool is `bool`, and an int or a double is `number`. JSON can omit `type`, and that key keeps any literal. `Check` rejects a value of another type.
- `State` on the page root sets the initial literal. `Set` writes one key. `Toggle` flips a bool. A missing key starts at false, so the first toggle stores true. `Increment` adds a step, which defaults to 1. A missing key starts at 0. An `entry` id uses that id as a key.
- `Trigger` on the page root runs one `set`, `toggle`, or `increment` when that key changes. The initial copy does not run it. Writing the same value does not run it. The trigger's own writes do not run further triggers. A navigate, a popup, an intent, a submit, or a back action is rejected.
- `Check` and `Parse` reject a `state` entry that breaks these rules. A `set`, a `toggle`, an `increment`, or an entry write that breaks them fails at render.
- A missing entry value stores nothing. An empty string is a literal.
- Those values live with the render. A new page builds a new bag. A new version of that page merges the bag and does not run triggers. Disposing the view drops it. Forge does not cache or persist the bag.
- They are not hashed into `version`, and they are not sent back unless an action such as `Submit` asks the host to read them. Domain values stay in the data document.

```csharp
ForgeDsl.Button(ForgeDsl.Lit("Open"))
    .OnTap(ForgeDsl.Navigate("detail", Presentation.Push));

ForgeDsl.Label(ForgeDsl.Path("title"));

ForgeDsl.VStack(
        ForgeDsl.Label(ForgeDsl.Path("state.count")),
        ForgeDsl.Button(ForgeDsl.Lit("Toggle"))
            .OnTap(ForgeDsl.Toggle("open")))
    .State("count", 0)
    .State("open", false)
    .Trigger("open", ForgeDsl.Increment("count"));
```

The button caption is a literal. The label text is data. `count` is a number and `open` is a bool. Toggling `open` adds 1 to `count`. The [form](examples/form.md) example keeps typed fields in the screen bag.

## Custom properties

Every settable property of a catalog primitive travels under `properties`.

- The method name is the MAUI setter. The document key is that name in camelCase.
- `Parse` lowers a known property to an id and a converted value. `Render` calls the generated setter.
- An unknown property on a catalog primitive fails `Parse`.
- A property that was not in that build needs a new app build, because an iOS publish keeps only the setters the table calls.

`Custom` sets a property outside that table. It is a `custom` object on the node.

- The name is camelCase: a lowercase letter, then letters or digits.
- On a catalog primitive, the name must not be a generated property of that primitive, or `semanticDescription` or `headingLevel`.
- The name must not also appear in `properties`.
- The value is a literal, an expression, a thickness, an object, or a component. `Check` and `Parse` only check that shape.
- `Render` does not interpret the value. The factory reads it.

A name that is not a catalog primitive keeps its properties. `Custom` values are added to that map. A catalog factory receives only the custom map, and packed properties still apply. The map is empty when the node sets none.

```csharp
ForgeDsl.Label(ForgeDsl.Path("title"))
    .FontSize(22)
    .Custom("caption", ForgeDsl.Lit("New"));

ForgeDsl.Component("badge")
    .Value(ForgeDsl.Path("item.tag"))
    .Custom("caption", ForgeDsl.Lit("New"))
    .Margin(24, 8);
```

`FontSize` on the label is packed. `caption` stays in `custom`. `Margin` on the badge stays in `properties`, because `badge` is not a catalog primitive, and `caption` is added beside it. An unknown name in `properties` on a label still fails `Parse`. The pair of snippets is in [Custom component](examples/custom-component.md).

`ReactorForge.DSL.Semantics` sets `semanticDescription` and `headingLevel`. Those attached properties are not on `ForgeDsl`. The property catalog, colors, and object shapes are in the [reference](reference.md#properties).
