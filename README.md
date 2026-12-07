# Reactor.Forge

Server-driven UI for [MauiReactor](https://github.com/adospace/reactorui-maui).

`ForgeDsl` builds a document. `Document` takes a version. `Define` stores a template and `Screen` stores a screen. `Use` places a template by name. Expressions, action commands, literals, and property values are C# unions. An opcode is a record, and its name is the JSON key. A component has a name, an optional value path, child components, and the other fields in `docs/PLAN.md`. Empty fields are omitted from JSON. Each built-in primitive has a factory. `Page` and `VStack` take children. `Label` takes a value path, and a string argument is that path. `Lit` writes a `lit` object, because a string `value` is a path. `CollectionView` takes an items path and its prototypes. Property methods such as `TextColor`, `FontSize`, and `Padding` write `properties`. A string property is a literal. `Id` sets the node id. `Play` names a registered Reactor.Motion recipe and can set a child id, another motion to follow, and a row stagger. `Motion` appends that instruction. Motions are not played. `Forge.Parse` reads that document, and it stores the segments of a `value` or `items` path such as `author.city`. It lowers a `value` or a `when` into opcodes and folds a formula with no path to a literal. It lowers a built-in `properties` object into packed records. A literal color, size, or thickness is converted once. An expression keeps its opcodes. An unknown property name fails `Parse`. `Forge.Render` calls the generated setter for each record the document set. A collection row reads that same list. `Forge.Component` adds a factory for a name, or replaces one. The factory receives the resolved value and the child nodes. `Forge.Render` takes a document, a screen name, and the data document. It walks that screen, runs `value` opcodes, and skips a node whose `when` is false, along with its children. A name in `components` expands before the registry is consulted. A registered name is not replaced by a template, so a template cannot replace a registered primitive. `items` selects an array. The children are prototypes. The first `when` that matches builds that row, and a child with no `when` matches the rest. That row is the scope for `value`. A screen `state` object holds initial literals. A `set` action writes that bag and `Render` runs again on the same document. A path that starts with `state` reads the bag. `Parse` records the state keys each expression reads. The DSL factories do not render. `Forge.Parse` returns the cached document when `version` is unchanged. The cache holds the opcodes and the packed properties. Screen state is not part of the cache. Every catalog primitive is registered, from `page` and `label` through `hybridWebView`. A `page`, `scrollView`, `vScrollView`, `hScrollView`, `border`, `contentView`, or `refreshView` with one child uses that child. Several children of those hosts, other than `page`, sit in a `vStack`. Several children of a `page` sit in a grid, and a collection or a scroll view takes the remaining height. `vStack`, `hStack`, `grid`, `absoluteLayout`, and `flexLayout` place every child. A `grid` with several children places them in two columns. `collectionView` and `carouselView` show each repeated prototype as an item. One child with no `when` repeats for every row. `label`, `button`, `image`, `imageButton`, `entry`, `editor`, `searchBar`, `checkBox`, `switch`, `slider`, `stepper`, `datePicker`, `timePicker`, `picker`, `radioButton`, and `progressBar` map the evaluated `value` onto the matching MauiReactor node. An `entry` with an `id` seeds that screen-state key from `value` when the bag does not hold it. Keystrokes write the key and do not call `Render` unless another node reads that key. A tap that opens a screen calls the handler registered with `Forge.Navigate`, passing the screen name, the current row, and the screen state. `{ "action": "back" }` calls `Forge.Back` with that row and the state. `{ "action": "navigate", "url": { "path": "href" } }` loads another document. A string url is that address. A path is read from the tapped row. A relative url resolves against the current document, and the row is the next page's data. Without `OnNavigate`, `ForgeView` loads that url and `Back` returns to the previous document. With `OnNavigate`, the shell receives the url and the row, pushes another `ForgeView`, and owns the back stack. Both paths use `IForgeService.Load`. A popup action is not invoked. A submit action calls the handler registered with `Forge.Submit`, passing the form name, the field snapshot, the current row, and the screen state. The snapshot is the action's `fields`, or every entry `id` on the screen. The values are the screen state for those keys. `ForgePhase` is a union of `Loading`, `Rendered`, and `Failed`. `Loading` is only a caller's starting phase. A render returns `Rendered` or `Failed`. `IForgeService.Render` reads a structure document and a data document. `Load` fetches the structure from a URL. The service does not keep the document, the data, or the phase. The app registers `IForgeService` with its own `HttpClient`. `ForgeView` injects that service and stores the phase, so the page does not keep a document, a data node, and an error. `Url`, `Data`, and `Screen` select the document. `Loading`, `Rendered`, and `Failed` are optional views. A new `Data` value renders the structure already loaded. A new `Url` cancels the previous load.

## Layout

| Path | Role |
|---|---|
| `src/ReactorForge.DSL` | Packable server DSL. Assembly `Reactor.Forge.DSL`. |
| `src/ReactorForge` | Packable MAUI client. Assembly `Reactor.Forge`. |
| `src/ReactorForge.Generators` | Build tool. Emits property ids when the client compiles. Not a package. |
| `samples/Sample` | MauiReactor sample app. |
| `samples/Api` | ASP.NET Core host. Uses the DSL. Not a package. |
| `tests/ReactorForge.DSL.Tests` | xUnit tests for the DSL. `net11.0`. |
| `tests/ReactorForge.Tests` | xUnit tests for the MAUI client. `net11.0`. |
| `ReactorForge.slnx` | Solution. |
| `Directory.Packages.props` | Central package versions. |

## Building

Install the .NET 11 SDK and the MAUI workload, then test the library.

```
dotnet workload install maui
dotnet test ReactorForge.slnx
dotnet run --project samples/Api
```

The API listens on `http://localhost:5257` and `https://localhost:7293`. `GET /components/{name}` returns one document for that catalog primitive. The version is `component-{name}`. An unknown name is a 404. The host references `ReactorForge.DSL` and returns that document. It does not return MauiReactor nodes. The sample homepage is a MauiReactor list of every catalog primitive. It uses the Lexend type, Phosphor icons, and page chrome from the Reactor.Motion sample. A tap pushes a MauiReactor content page with a back bar. That page hosts `ForgeView` at `http://localhost:5257/components/{name}`. The data document is four rows, titled One through Four. A `page` document is the content page itself. The other names sit inside a content page. Layout documents show tiles, rows, and columns.

`net11.0` is the design-time target. Android, iOS, and Mac Catalyst are the app targets on this machine. Windows is included when the build runs on Windows.

## License

MIT. See [LICENSE](LICENSE).
