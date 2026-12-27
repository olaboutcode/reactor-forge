# Reactor.Forge

Reactor.Forge is server-driven UI for MauiReactor. The server sends a document. The app renders it from registered components. The public client type is `Forge`, in the same role as Reactor.Motion's `Motion`. The server builder is `ForgeDsl`.

`docs/PLAN.md` is the design and the implementation list. `README.md` is the short landing page. The behavior is in `docs/architecture.md`, `docs/getting-started.md`, `docs/document-model.md`, `docs/runtime.md`, `docs/motion.md`, `docs/examples/`, and the detailed `docs/reference.md`. Until the plan is finished, the plan and those docs disagree. Read the Implementation section and the source before editing. A section of the plan is a target. The source is the behavior.

## Layout

- `src/ReactorForge.Document` is the packable document. Namespace `ReactorForge.Document`. Assembly and package id `Reactor.Forge.Document`. It references neither MAUI nor the server builder. `InternalsVisibleTo` includes `Reactor.Forge`, `Reactor.Forge.DSL`, `Reactor.Forge.Motion.DSL`, `ReactorForge.Tests`, and `Reactor.Forge.CLI`.
- `src/ReactorForge.DSL` is the packable server DSL. Namespace `ReactorForge.DSL`. Assembly and package id `Reactor.Forge.DSL`. It references the document package. It does not reference MAUI or MauiReactor.
- `src/ReactorForge.Motion.DSL` is the packable motion DSL. Namespace `ReactorForge.Motion.DSL`. Assembly and package id `Reactor.Forge.Motion.DSL`. It references the document package. It owns the motion instruction and the `motions` array. It does not reference MAUI, MauiReactor, or Reactor.Motion. `InternalsVisibleTo` includes `Reactor.Forge.Motion` and `ReactorForge.Motion.DSL.Tests`.
- `src/ReactorForge` is the packable MAUI client. Namespace `ReactorForge`. Assembly and package id `Reactor.Forge`. It references the document package and does not reference the DSL. `InternalsVisibleTo` includes `ReactorForge.Tests`, `Reactor.Forge.Motion`, and `Reactor.Forge.CLI`.
- `src/ReactorForge.CLI` is the preview tool. Namespace `ReactorForge.CLI`. Assembly name `Reactor.Forge.CLI`. It is not a package. It references the DSL and the client. `dotnet run --project src/ReactorForge.CLI -- <document>` checks a JSON file or a `.cs` snippet, prints the JSON, and evaluates a page when `--data` or `--page` is set. `--help` and `-h` print what the tool can do. `InternalsVisibleTo` includes `ReactorForge.CLI.Tests`.
- `src/ReactorForge.Motion` is the packable motion client. Namespace `ReactorForge.Motion`. Assembly and package id `Reactor.Forge.Motion`. It targets `net11.0`. It references `Reactor.Forge`, `Reactor.Forge.Motion.DSL`, and the `Reactor.Motion` NuGet package. `InternalsVisibleTo` is `ReactorForge.Motion.Tests`.
- `src/ReactorForge.WebPlayground` is the playground host. Namespace `ReactorForge.WebPlayground`. It is not a package and it is not a warning gate. It references the DSL and the document package. It does not reference MAUI or `Reactor.Forge`. `POST /playground/compile` compiles a snippet and stores nothing. `POST /playground/check` runs `ForgeDsl.Check` and stores nothing. `POST /playground` stores a document and optional data under an id that is not a counter. `PUT /playground/{id}` replaces that entry and pushes `changed` on `GET /playground/{id}/events`. The page at `/` authors the document as a snippet, validates, saves the compiled document, and shows the share URL and a QR code. The store is in memory.
- `src/ReactorForge.MauiPlayground` is the playground preview. Namespace `ReactorForge.MauiPlayground`. Application id `com.olaboutcode.reactorforge.playground`. It is not a package, it is not a warning gate, and it has no test project. It references `Reactor.Forge`. It does not reference the DSL. The page takes a share URL. Android opens a URL whose path starts with `/playground`. A QR photo fills that field. `Forge.Parse` reports a document error. A success shows `ForgeView` with the stored data. `changed` and Reload fetch again and replace the view. `PlaygroundComponents.Register` runs at startup and registers no extra component.
- `src/ReactorForge.Generators` emits property ids and setters when the client compiles. The net11.0 build checks `ForgeDsl.Properties.cs`, `PropertyEnums.cs`, and the document `Internals/PropertyCatalog.cs` against that walk. Pass `update` as the generator's last argument to rewrite the files. It is not a package and it is not in the solution.
- `templates` is `dotnet new reactor-forge`. It holds `ForgeClient` and `ForgeServer`. `ForgeClient` calls `UseReactorForge` and registers `ConfigureClient`, `ConfigureCache` with `CacheFirst`, `ConfigureDocumentValidator`, `ConfigureTokens` with an empty map, and `ConfigureDebug` in a debug build. It does not reference `Reactor.Forge.Motion`. On Linux it targets `net11.0` and Android. iOS and Mac Catalyst are added on the other systems. `ForgeServer` returns one `ForgeDsl` document. It is not a test project and it is not in the solution.
- `samples/Server` is the local ASP.NET host. It references the DSL and the motion DSL. It is not a package and it has no test project.
- `samples/ClientApp` is the MauiReactor app. Application id `com.olaboutcode.reactorforge.sample`. It references the motion client and calls `ConfigureMotion` through `UseReactorForge` before the first parse. That call registers `IForgeService` with a 10 second timeout. The same callback verifies the host signature with `ConfigureDocumentValidator`. It is not a warning gate.
- `tests/ReactorForge.DSL.Tests` is xUnit on `net11.0` with no MAUI workload.
- `tests/ReactorForge.Motion.DSL.Tests` is xUnit on `net11.0` with no MAUI workload.
- `tests/ReactorForge.Tests` is xUnit on `net11.0` with `UseMaui`.
- `tests/ReactorForge.Motion.Tests` is xUnit on `net11.0` with `UseMaui`.
- `tests/ReactorForge.CLI.Tests` is xUnit on `net11.0`. The tool evaluates through the client, so the test builds `Reactor.Forge`.
- `tests/ReactorForge.WebPlayground.Tests` is xUnit on `net11.0` with no MAUI workload.
- `Directory.Packages.props` holds package versions. `global.json` pins the SDK to `11.0.100` with `rollForward` `latestFeature`.

C# namespaces are `ReactorForge`, `ReactorForge.Document`, and `ReactorForge.DSL`. `ReactorForge.DSL.Semantics` holds the screen-reader description and heading. MAUI defines those attached properties, and MauiReactor does not wrap them. The package ids stay dotted. Each library has its own test project, except the document package, which the DSL and client tests cover. Sample apps do not get one. The template does not get one.

## What the code does today

`docs/reference.md` is the field-by-field behavior. The guides next to it cover the architecture, the template, the document model, the runtime, motion, and the examples.

`Forge.Parse` returns the document from `Reactor.Forge.Document`. The client does not reference `Reactor.Forge.DSL`. The host references the DSL and does not reference MAUI. JSON is the payload the host sends.

The sample does not use a DSL type. A value the app reads, such as `Presentation`, is a type in `ReactorForge`. The document stores `ReactorForge.Document.Presentation`.

A type that is not the public API is `internal`. Its file is in `Internals`, and its namespace is `ReactorForge.Internals` or `ReactorForge.Document.Internals`.

## Design constraints

Keep these while implementing `docs/PLAN.md`.

The structure document carries no domain text. Data is a second JSON document. A string `value` in the document is a key path. The DSL writes that path with `Path` and characters with `Lit`. An object is an expression from the fixed opcode list: `path`, `lit`, `eq`, `ne`, `lt`, `gt`, `and`, `or`, `not`, `add`, `sub`, `mul`, `div`, `concat`, `if`, `coalesce`, `format`, `token`, `filter`, `map`, `count`, `sum`, `min`, `max`, `contains`, `startsWith`, `endsWith`. `filter`, `map`, `count`, `sum`, `min`, and `max` walk at most 1000 elements. The element is the scope. The result is not stored in the page bag. `Parse` lowers it to opcodes and folds one with no path. `token` stays an opcode until `Render`. `Render` switches on those opcodes. A path that starts with `state` reads the screen state bag. Forge keeps only a small per-page bag of literals for purely local values. It is not a state manager. A value is a string, a number, or a bool. A key is one identifier. The bag stays at or under 4 KB. `State` records the type from the value: a string, a bool, or a number. Check rejects a value of another type. Toggle flips a bool. Increment adds a number. A trigger on a key runs one set, toggle, or increment when that key changes. Check and Parse reject a state entry that breaks those rules. A set, a toggle, an increment, or an entry write that breaks them fails at render. A new page builds a new bag, and disposing the view drops it. Forge does not cache or persist the bag. Domain data stays in the data document. `when` skips a node when it is false. A collection's one child is the row. Several children are cases and one `default`, and the default is last. The first true case builds the row, and the default matches the rest. A row that matches nothing fails render. A prototype does not set `when`. A collection can name a key path. Render evaluates it once per row and reuses the row with that string. A missing key keeps the index. `semanticDescription` and `headingLevel` travel under properties. Their builder is `ReactorForge.DSL.Semantics`, not `ForgeDsl`. Render sets the screen-reader description and heading level. An unknown heading level fails Parse. Reflection and `Expression.Compile()` break an iOS AOT publish. There is no loop and no user-defined function.

One node shape. Fields the node does not use are omitted. There is no public node kind and no `kind` field. Layout and lists are fields on that node. Motion is not a field on it.

A complex component is a named template of smaller nodes in the document's `components` map. `prayer-card` is that template. `Render` expands a template before it consults the registry. A template cannot replace a registered primitive. `RegisterComponent` on the `UseReactorForge` builder adds a name or replaces one, including a built-in.

Document names are camelCase factory names: `label`, `vStack`, `collectionView`. Forge registers the MauiReactor primitive set. An app registers what it invented and the primitives it replaces. Every settable property of a primitive travels under `properties`. The property table is generated when Reactor.Forge is compiled, so a later payload can set any of those properties without an app build. `Parse` lowers a known property to an id and a converted value. `Render` calls the generated setter for the properties the document set. An unknown property on a catalog primitive fails at `Parse`. `Custom` sets a property outside that table. The name is camelCase and must not collide with a generated property of that primitive. `Check` and `Parse` reject a bad name. `Render` passes the value to the factory and does not interpret it. A name that is not a catalog primitive keeps its properties. `Render` evaluates them and passes the map to the factory. An object property stays a JSON object. A property that was not in that build needs a new app build, because an iOS publish keeps only the setters the table calls.

The navigation shell, edge swipe, drag, pinch, scrubbing, audio, lock screen, auth, and payment stay in the app. The app owns every page and the back stack. A navigation calls `OnNavigation`. A popup and a named intent call `OnIntent`. The view does not open the popup and does not perform the named call. Motion is not part of `Reactor.Forge`, `Reactor.Forge.Document`, or `Reactor.Forge.DSL`. `Reactor.Forge.Motion.DSL` records Reactor.Motion calls, including `Timeline`, and reads and writes the `motions` array. An unknown call fails there. `Reactor.Forge.Motion` replays a recipe through `Motion.Define` or `Motion.Timeline` after the children exist. `BindMotion` does not start playback. `ForgeMotion.OnBind` receives the `MotionPlayer`. A document button calls `forward`, `reverse`, `pause`, `reset`, or `resume` on the player named by the motion `id`. `Transform`, `OnBeat`, and the other callbacks are not document calls. Drag, pinch, press, and scrub stay in the app.

## Names

Use `Forge` on the client and `ForgeDsl` on the server. Keep the namespace `ReactorForge` with no dot in the first segment.

Leave these names out. They were removed or rejected: `MauiForge`, `Language`, `ReactorForge.Web`, `ForgeLibrary`, a `Component` whose member is `Type`, `Bindings`, `Props`, and `Kind`.

## Implementation

The numbered list at the end of `docs/PLAN.md` is the order. Each item is its own change and leaves the tests green. Do not start the following item in the same change. When an item lands, update the paragraph in that file that says what the code still has.

## Build

Warnings fail the packable libraries and the test projects. `Directory.Build.targets` sets that after `IsPackable` and `IsTestProject` are known. The sample is excluded. The preview tool is neither packable nor a test project, so its project sets the same flag.

VS Code passes `EnableHotReload` to every project. The packable libraries and the preview tool treat that property as local and leave it off. The generated tap initializer is a public type, and compiling it into a library and a project that references that library fails the build. The sample app keeps hot reload.

DSL tests do not need the MAUI workload. This is the `dsl` CI job. It runs both DSL test projects and the playground host tests.

```bash
dotnet test tests/ReactorForge.DSL.Tests/ReactorForge.DSL.Tests.csproj -c Release --nologo
dotnet test tests/ReactorForge.Motion.DSL.Tests/ReactorForge.Motion.DSL.Tests.csproj -c Release --nologo
dotnet test tests/ReactorForge.WebPlayground.Tests/ReactorForge.WebPlayground.Tests.csproj -c Release --nologo
```

Client tests need the MAUI workload. Build and test `net11.0`. This is the `test` CI job. It runs both MAUI test projects. A device build is separate.

```bash
dotnet test tests/ReactorForge.Tests/ReactorForge.Tests.csproj -c Release -f net11.0 --nologo
dotnet test tests/ReactorForge.Motion.Tests/ReactorForge.Motion.Tests.csproj -c Release -f net11.0 --nologo
```

The preview tool tests build `Reactor.Forge`, so they need the same workload.

```bash
dotnet test tests/ReactorForge.CLI.Tests/ReactorForge.CLI.Tests.csproj -c Release --nologo
```

`dotnet test ReactorForge.slnx` also builds the MAUI app targets. Use the project commands above unless the change touches the sample or the solution.

Package versions live in `Directory.Packages.props`. `xunit.runner.visualstudio` stays on `3.1.4`. Version `4` is the xUnit v3 runner.

Android minimum is API 24. The Android workload build expects SDK API 37. Mac Catalyst minimum is 17.0. iOS minimum is 15.0. `samples/ClientApp` sets `ValidateXcodeVersion` to false because the installed Xcode can be newer than the version the iOS workload checks. Android CI uses Java 21.

## Style

File-scoped namespaces. A method, constructor, or local function is expression-bodied only when the body fits on one line. A body that wraps uses braces. Lambdas may stay expression-bodied.

A `<summary>` tag is on its own line. The text is the line between the tags.

String dictionaries take an explicit comparer. Use `StringComparer.Ordinal`.

Meziantou.Analyzer is on. A type lives in a namespace, and the file name matches the type name. The cases of a union share that union's file.

xUnit method names may use underscores. Library names do not. `CA1707` is suppressed on the test projects.

A sample screen shows a behavior the library already has. Do not add a library API so that one sample can be written.

## Docs

Update a doc when the change affects it. Skip a doc the change does not touch.

- Landing page: `README.md`.
- Behavior: `docs/architecture.md`, `docs/getting-started.md`, `docs/document-model.md`, `docs/runtime.md`, `docs/motion.md`, `docs/examples/`, and `docs/reference.md`.
- Public member comments: the XML comments.
- Design or the implementation list: `docs/PLAN.md`.
- Agent workflow or build rules: `AGENTS.md`.

Leave each doc describing the behavior the code now has. `README.md` stays the short landing page. The guides and `docs/reference.md` are the behavior. `AGENTS.md` and the status paragraph in `docs/PLAN.md` do not copy it. `docs/PLAN.md` describes a target inside the Implementation list and the paragraph that says what the code still has.

## Changes

A new feature starts as a GitHub issue. The issue says what the feature does. Read it before editing.

Work for that issue happens on a branch created for it. `main` stays free of the unmerged work.

Update the docs the change affects, in the same change. See [Docs](#docs).

Merging into `main` deletes that branch locally and on origin.

Do not commit, push, or merge unless the user asks. Leave the issue open while the branch is unmerged.
