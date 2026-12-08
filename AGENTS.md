# Reactor.Forge

Reactor.Forge is server-driven UI for MauiReactor. The server sends a document. The app renders it from registered components. The public client type is `Forge`, in the same role as Reactor.Motion's `Motion`. The server builder is `ForgeDsl`.

`docs/PLAN.md` is the design and the implementation list. `README.md` describes the code that exists. Until that list is finished, the two files disagree. Read the Implementation section and the source before editing. A section of the plan is a target. The source is the behavior.

## Layout

- `src/ReactorForge.DSL` is the packable server DSL. Namespace `ReactorForge.DSL`. Assembly and package id `Reactor.Forge.DSL`. It does not reference MAUI or MauiReactor. `InternalsVisibleTo` includes `Reactor.Forge` and `ReactorForge.Tests`.
- `src/ReactorForge` is the packable MAUI client. Namespace `ReactorForge`. Assembly and package id `Reactor.Forge`. `InternalsVisibleTo` is `ReactorForge.Tests`.
- `src/ReactorForge.Generators` emits property ids and setters when the client compiles. It is not a package and it is not in the solution.
- `samples/Api` is the local ASP.NET host. It references the DSL. It is not a package and it has no test project.
- `samples/Sample` is the MauiReactor app. Application id `com.olaboutcode.reactorforge.sample`. It is not a warning gate.
- `tests/ReactorForge.DSL.Tests` is xUnit on `net11.0` with no MAUI workload.
- `tests/ReactorForge.Tests` is xUnit on `net11.0` with `UseMaui`.
- `Directory.Packages.props` holds package versions. `global.json` pins the SDK to `11.0.100` with `rollForward` `latestFeature`.

C# namespaces are `ReactorForge` and `ReactorForge.DSL`. The package ids stay dotted. Each library has its own test project. Sample apps do not get one.

## What the code does today

`ComponentNode` is a sealed record: required `Name`, then `Title`, `Id`, `Value`, `Items`, `When`, `Children`, `Actions`, `Motions`, `Properties`, and `State`. `Value` and `When` are the `Expr` union. `Properties` are the `PropertyValue` union. `State` values are the `Literal` union. An action's command is the `Command` union. JSON omits empty fields and still uses the document shape. A missing field deserializes as null or an empty list.

`ForgeDsl` builds those unions: `Component`, `Path`, `Lit`, the opcode factories, `Navigate`, `Popup`, `Set`, `Submit`, `Back`, `Value`, `When`, `Property`, `On`, and `With`. Each built-in primitive also has a factory, such as `VStack`, `Label`, and `CollectionView`. A string argument is a key path. The factory sets the name and, where that primitive takes them, the children, the value, or the items path. Property methods such as `TextColor`, `FontSize`, and `Padding` write `properties`. A string property is a literal, including a color, an enum name, a date, and a time. `Document`, `Define`, `Page`, and `Use` build a document. `Page` stores a named body and an optional title. `Use` is a component whose name is the template. `Id` sets the node id. `Play` names a registered Reactor.Motion recipe and can set a child id, another motion to follow, and a row stagger. `Motion` appends that instruction. Motions are not played.

`Forge.Parse` returns a `ForgeDocument`: `version`, `components`, and `pages`. A missing or blank version throws `FormatException`. An entry whose component name is missing throws `FormatException`. A payload that is not a JSON object throws `JsonException`. Empty maps are omitted. A document with no pages throws `FormatException`. `Forge.Parse` returns the cached document when `version` is unchanged. The cache holds the opcodes and the packed properties. Screen state is not part of the cache. `Parse` stores the segments of each string `value` and `items` path. `author.city` is `author`, then `city`. It lowers a `value` or a `when` into a postfix opcode list and folds an expression with no `path` to a literal. `Forge.Component` adds a factory for a name, or replaces one. The factory receives the resolved value and the child nodes. A factory can also receive the evaluated properties. A catalog name passes an empty map and still applies its packed properties. `Forge.Render(document, page, data)` walks that page, runs `value` opcodes against the data document, and skips a node whose `when` is false, along with its children. A missing name or a missing page throws `InvalidOperationException`. A name in `components` expands before the registry is consulted. A registered name is not replaced by a template, so a template cannot replace a registered primitive. `items` selects an array. The children are prototypes. A picker `items` path is an array of strings, and the value selects a matching choice. The first `when` that matches builds that row, and a child with no `when` matches the rest. That row is the scope for `value`. A screen `state` object holds initial literals. A `set` action on tap writes that bag and asks the mounted component to render again. `Apply` writes the bag and renders the same document again. A path that starts with `state` reads the bag. `Parse` records the state keys each expression reads. `Parse` lowers a built-in property into a packed record. A literal color, number, thickness, or enum is converted once. An expression keeps its opcodes. An unknown name fails `Parse`. `Render` calls the generated setter for the records the document set. A collection row reads that same list and does not copy it. `Apply` writes the records onto a MauiReactor component. Every catalog primitive is registered, from `vStack` and `label` through `indicatorView`. `graphicsView`, `webView`, and `hybridWebView` are not catalog primitives. An app registers one with `Forge.Component` when it owns that canvas, browser, or bridge. A `scrollView`, `vScrollView`, `hScrollView`, `border`, `contentView`, or `refreshView` with one child uses that child. Several children of those hosts sit in a `vStack`. The page entry is the body, and it is a view. Its `title` is available on `Rendered.Title`, and the host applies it to the page it already owns. When the page name is omitted and the document has one page, that page is used. Several pages and no name throw `InvalidOperationException`. `vStack`, `hStack`, `grid`, `absoluteLayout`, and `flexLayout` place every child. A `grid` with several children places them in two columns. `collectionView` and `carouselView` show each repeated prototype as an item. One child with no `when` repeats for every row. `label`, `button`, `image`, `imageButton`, `entry`, `editor`, `searchBar`, `checkBox`, `switch`, `slider`, `stepper`, `datePicker`, `timePicker`, `picker`, `radioButton`, and `progressBar` map the evaluated `value` onto the matching MauiReactor node. An `entry` with an `id` seeds that screen-state key from `value` when the bag does not hold it. Keystrokes write the key and do not call `Render` unless another node reads that key. A tap calls the handler passed to that render. The handler receives one intent, the current row, and the screen state. A page intent names a page in this document. `{ "action": "back" }` asks the host to go back. `{ "action": "navigate", "url": { "path": "href" } }` names another document. A string url is that address. A path is read from the tapped row. A relative url resolves against the current document first. `presentation` is the `Presentation` enum, `push` or `sheet`, when the action names one. JSON writes those names. The host chooses the transition. A missing handler throws when the tap runs. `ForgeView` reports the tap and keeps no history. A popup action is not invoked. A submit action calls the handler registered with `Forge.Submit`, passing the form name, the field snapshot, the current row, and the screen state. The snapshot is the action's `fields`, or every entry `id` on the screen. The values are the screen state for those keys. `ForgePhase` is a union of `Loading`, `Rendered`, and `Failed`. `Loading` is only a caller's starting phase. A render returns `Rendered` or `Failed`. `IForgeService.Render` reads a structure document and a data document. `Load` fetches the structure from a URL. The service does not keep the document, the data, or the phase. The app registers `IForgeService` with its own `HttpClient`. `ForgeView` injects that service and stores the phase, so the page does not keep a document, a data node, and an error. It keeps the screen state for the current page, and a later render uses that bag. `Url`, `Data`, and `Page` select the document. `OnTitle` receives the page title. `Loading`, `Rendered`, and `Failed` are optional views. A new `Data` value renders the structure already loaded. A new `Url` cancels the previous load.

`GET /components/{name}` returns one document for that name. A catalog name shows that primitive. `badge` is a component the app registers. The version is `component-{name}`. An unknown name is a 404. `GET /navigation` returns the navigation document. Its version is `navigation`. `GET /commands` returns the command document. Its version is `commands`. `GET /expressions` returns the expression document. Its version is `expressions`. `GET /when` returns the when document. Its version is `when`. `GET /templates` returns the template document. Its version is `templates`. `GET /state` returns the state document. Its version is `state`. `GET /properties` returns the property document. Its version is `properties`. The host returns that document and does not return MauiReactor nodes. It listens on `http://localhost:5257` and `https://localhost:7293`.

The client project references `ReactorForge.DSL` so `Forge.Parse` can return `ForgeDocument`. The design separates the packages once they share a document shape. Leave the reference until the issue that performs that split.

## Design constraints

Keep these while implementing `docs/PLAN.md`.

The structure document carries no domain text. Data is a second JSON document. A string `value` is a key path. An object is an expression from the fixed opcode list: `path`, `lit`, `eq`, `ne`, `lt`, `gt`, `and`, `or`, `not`, `add`, `sub`, `mul`, `div`, `concat`, `if`, `coalesce`. `Parse` lowers it to opcodes and folds one with no path. `Render` switches on those opcodes. A path that starts with `state` reads the screen state bag. `when` skips a node when it is false. A collection's children are prototypes, and the first match builds the row. Reflection and `Expression.Compile()` break an iOS AOT publish. There is no loop and no user-defined function.

One node shape. Fields the node does not use are omitted. There is no public node kind and no `kind` field. Layout, lists, and motion are fields on that node.

A complex component is a named template of smaller nodes in the document's `components` map. `prayer-card` is that template. `Render` expands a template before it consults the registry. A template cannot replace a registered primitive. `Forge.Component` adds a name or replaces one, including a built-in.

Document names are camelCase factory names: `label`, `vStack`, `collectionView`. Forge registers the MauiReactor primitive set. An app registers what it invented and the primitives it replaces. Every settable property of a primitive travels under `properties`. The property table is generated when Reactor.Forge is compiled, so a later payload can set any of those properties without an app build. `Parse` lowers a known property to an id and a converted value. `Render` calls the generated setter for the properties the document set. An unknown property on a catalog primitive fails at `Parse`. A name that is not a catalog primitive keeps its properties. `Render` evaluates them and passes the map to the factory. An object property stays a JSON object. A property that was not in that build needs a new app build, because an iOS publish keeps only the setters the table calls.

The navigation shell, edge swipe, drag, pinch, scrubbing, audio, lock screen, auth, and payment stay in the app. The app owns every page and the back stack. A tap is one intent, and `ForgeView` reports it. A motion is an instruction played through Reactor.Motion after the children exist.

The node fields in the code are `name`, `title`, `id`, `value`, `items`, `when`, `children`, `actions`, `motions`, `properties`, and `state`. Empty fields are omitted. `Expr`, `Literal`, `Command`, and `PropertyValue` are C# unions, and each union's cases share its file. `Opcode` is a record, and `Name` is the JSON key. `Parse` returns the cached document when `version` is unchanged. The cache holds the opcodes and the packed properties. Screen state is not part of the cache. The sample homepage lists every catalog primitive, then `badge` under Custom, then navigation examples, then command examples, then expression examples, then when examples, then template examples, then state examples, then property examples. `badge` and each catalog name come from `GET /components/{name}`. The navigation example is `GET /navigation`. Its pages are `show`, `pushed`, and `sheet`. A button calls `Navigate` with `Presentation.Push` or `Presentation.Sheet`. The host pushes that page, or presents it as a modal. `Back` pops the page, and dismisses the modal when one is open. The command example is `GET /commands`. Its version is `commands`. Its pages are `show`, `navigate`, `arrived`, `set`, `submit`, and `popup`. Buttons call `Navigate`, `Set`, `Submit`, `Popup`, and `Back`. The host pushes a page and reports a url. `Set` writes one screen-state key and the label reads it. `Submit` sends the entry to the host. `Popup` names a popup and this build does not open it. The expression example is `GET /expressions`. Its version is `expressions`. Its page is `show`. Each label is one opcode: `Eq`, `Ne`, `Lt`, `Gt`, `And`, `Or`, `Not`, `Add`, `Sub`, `Mul`, `Div`, `Concat`, `If`, and `Coalesce`. The sample data is `title` One, `other` Two, `count` 4, `limit` 10, `ready` true, `left` Good, and `right` morning. `note` is missing. The when example is `GET /when`. Its version is `when`. Its page is `show`. A false `when` hides that node and its children. The path `kind` is article, so a `when` that compares `kind` with article is shown, and a `when` that compares `kind` with audio is hidden. The rows are One with kind article, Two with kind audio, and Three with kind other. On a node with `items`, the first true `when` builds the row, a child with no `when` matches the rest, and a row that matches nothing is omitted. The template example is `GET /templates`. Its version is `templates`. Its page is `show`. `Define` stores `line` and `row`. `line` is a label of the path `title`. `row` is a `vStack` of `Use("line")` and a label of the path `note`. The page sets `items` to `rows` and its child is `Use("row")`. Inside a row, `title` and `note` come from that row. The rows are Alpha with note From the row template, and Beta with note Same template. `Define` also stores a template named `label`. `label` is a registered primitive, so that template is not used. The label on the page reads the path `title`, which is One. The state example is `GET /state`. Its version is `state`. Its page is `show`. `State` stores `ready` as the boolean false, `count` as the number 1, and `copied` as the text Empty. The labels read `state.ready`, `state.count`, and `state.copied`. `Set` writes `Not` of `state.ready`, `Add` of `state.count` and the literal 1, and the path `source`. The data document sets `source` to Copied. The property example is `GET /properties`. Its version is `properties`. Its page is `show`. `FontSize` reads the path `size`. The data document sets `size` to the number 28. `TextColor` reads the path `ink`. `ink` is the text #512BD4. `IsVisible` reads the path `state.shown`. `State` stores `shown` as the boolean true. `Set` writes `Not` of that path, so the first tap hides the label and the next tap shows it. The badge document sets `featured`, `count`, `note`, `caption`, `margin`, and `shadow`, and the app draws them. The list and the back bar use a few sizes and colors. The host theme sets the page, the navigation page, and the Lexend type. It does not set colors or sizes on the controls a document renders. A tap on a component pushes a MauiReactor content page with a back bar. That page hosts `ForgeView` at `http://localhost:5257/components/{name}`. The navigation example hosts `ForgeView` at `http://localhost:5257/navigation`. The data document is four rows, titled One through Four, choices One through Four for the picker, and an `item` with `tag` and `caption` for the badge. The sample list does not include `page`. The host applies the document title. Layout documents show tiles, rows, and columns. `ForgePhase` is a union of `Loading`, `Rendered`, and `Failed`. `Loading` is only a caller's starting phase. A render returns `Rendered` or `Failed`. `IForgeService.Render` reads a structure document and a data document. `Load` fetches the structure from a URL. The service does not keep the document, the data, or the phase. The app registers `IForgeService` with its own `HttpClient`. `ForgeView` injects that service and stores the phase, so the page does not keep a document, a data node, and an error. It keeps the screen state for the current page, and a later render uses that bag. `Url`, `Data`, and `Page` select the document. `OnTitle` receives the page title. `Loading`, `Rendered`, and `Failed` are optional views. A new `Data` value renders the structure already loaded. A new `Url` cancels the previous load. A tap calls the handler passed to that render. The handler receives one intent, the current row, and the screen state. A page intent names a page in this document. `{ "action": "back" }` asks the host to go back. `{ "action": "navigate", "url": { "path": "href" } }` names another document. A string url is that address. A path is read from the tapped row. A relative url resolves against the current document first. `presentation` is the `Presentation` enum, `push` or `sheet`, when the action names one. JSON writes those names. The host chooses the transition. A missing handler throws when the tap runs. `ForgeView` reports the tap and keeps no history. A popup action is not invoked. A submit action calls the handler registered with `Forge.Submit`, passing the form name, the field snapshot, the current row, and the screen state. The snapshot is the action's `fields`, or every entry `id` on the screen. The values are the screen state for those keys. Every catalog primitive is registered, from `vStack` and `label` through `indicatorView`. `graphicsView`, `webView`, and `hybridWebView` are not catalog primitives. An app registers one with `Forge.Component` when it owns that canvas, browser, or bridge. An action can open a page, open a popup, set state, or submit a form. A property is a color, a font size, a radius, or any other setter of that primitive. An `entry` id is a state key. Keystrokes write that key and skip `Render` unless another node reads it. The implementation order is the numbered list in `docs/PLAN.md`. GitHub issues `#17` through `#20` are expressions, screen state, form submit, and prototypes.

## Names

Use `Forge` on the client and `ForgeDsl` on the server. Keep the namespace `ReactorForge` with no dot in the first segment.

Leave these names out. They were removed or rejected: `MauiForge`, `Language`, `ReactorForge.Web`, `ForgeLibrary`, a `Component` whose member is `Type`, `Bindings`, `Props`, and `Kind`.

## Implementation

The numbered list at the end of `docs/PLAN.md` is the order. Each item is its own change and leaves the tests green. Do not start the following item in the same change. When an item lands, update the paragraph in that file that says what the code still has.

## Build

Warnings fail the packable libraries and both test projects. `Directory.Build.targets` sets that after `IsPackable` and `IsTestProject` are known. The sample is excluded.

VS Code passes `EnableHotReload` to every project. Both libraries treat that property as local and leave it off. The generated tap initializer is a public type, and compiling it into a library and a project that references that library fails the build. The sample app keeps hot reload.

DSL tests do not need the MAUI workload. This is the `dsl` CI job.

```bash
dotnet test tests/ReactorForge.DSL.Tests/ReactorForge.DSL.Tests.csproj -c Release --nologo
```

Client tests need the MAUI workload. Build and test `net11.0`. This is the `test` CI job. A device build is separate.

```bash
dotnet test tests/ReactorForge.Tests/ReactorForge.Tests.csproj -c Release -f net11.0 --nologo
```

`dotnet test ReactorForge.slnx` also builds the MAUI app targets. Use the project commands above unless the change touches the sample or the solution.

Package versions live in `Directory.Packages.props`. `xunit.runner.visualstudio` stays on `3.1.4`. Version `4` is the xUnit v3 runner.

Android minimum is API 24. The Android workload build expects SDK API 37. Mac Catalyst minimum is 17.0. iOS minimum is 15.0. `samples/Sample` sets `ValidateXcodeVersion` to false because the installed Xcode can be newer than the version the iOS workload checks. Android CI uses Java 21.

## Style

File-scoped namespaces. A method, constructor, or local function is expression-bodied only when the body fits on one line. A body that wraps uses braces. Lambdas may stay expression-bodied.

String dictionaries take an explicit comparer. Use `StringComparer.Ordinal`.

Meziantou.Analyzer is on. A type lives in a namespace, and the file name matches the type name. The cases of a union share that union's file.

xUnit method names may use underscores. Library names do not. `CA1707` is suppressed on the test projects.

A sample screen shows a behavior the library already has. Do not add a library API so that one sample can be written.

## Docs

Update a doc when the change affects it. Skip a doc the change does not touch.

- Public behavior: `README.md` and the XML comments on the public members.
- Design or the implementation list: `docs/PLAN.md`.
- Agent workflow or build rules: `AGENTS.md`.

Leave each doc describing the behavior the code now has. `docs/PLAN.md` describes a target inside the Implementation list and the paragraph that says what the code still has.

## Changes

A new feature starts as a GitHub issue. The issue says what the feature does. Read it before editing.

Work for that issue happens on a branch created for it. `main` stays free of the unmerged work.

Update the docs the change affects, in the same change. See [Docs](#docs).

Merging into `main` deletes that branch locally and on origin.

Do not commit, push, or merge unless the user asks. Leave the issue open while the branch is unmerged.
