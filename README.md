# Reactor.Forge

Server-driven UI for [MauiReactor](https://github.com/adospace/reactorui-maui). The server sends a document. The app renders it from registered components. The layout carries paths and presentation literals. A second JSON document carries the domain text. The host owns the pages, the chrome, and the back stack.

Forge keeps only a small per-page bag of literals for purely local values. It is not a state manager. A value is a string, a number, or a bool. A key is one identifier. The bag stays at or under 4 KB. Domain values stay in the data document.

## Getting started

Install the template, return one document, and host a `ForgeView` at that address.

```bash
dotnet new install templates
dotnet new reactor-forge
```

`ForgeServer` listens on `http://localhost:5080` and maps `GET /forge`:

```csharp
app.MapGet("/forge", () => ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Lit("Hello"))));
```

`ForgeClient` shows that page. The document has one page, so the name can be omitted:

```csharp
ContentPage(new ForgeView().Url("http://localhost:5080/forge"));
```

Run `ForgeServer`, then run `ForgeClient`. The label reads Hello. `Lit` writes those characters. `Path` reads a key from the data document, as in `Label(Path("title"))`. `ConfigureDebug` on `UseReactorForge` observes parse hits, render reasons, failures, restored places, and cleared bags, and it stays off until the app sets it.

The rest of the walk, a second page, and navigation are in [Getting started](docs/getting-started.md).

## Preview

`Reactor.Forge.CLI` checks a document and prints the JSON. Pass data to evaluate each path and opcode.

```bash
dotnet run --project src/ReactorForge.CLI -- --help
dotnet run --project src/ReactorForge.CLI -- home.json
dotnet run --project src/ReactorForge.CLI -- home.json --data data.json --page home
dotnet run --project src/ReactorForge.CLI -- home.cs --data data.json
```

`--help` and `-h` print what the tool can do. `home.cs` is a snippet that returns a `ForgeDocument`. A failed check prints the message and exits with code 1. A path reads the data document. A path that starts with `state` reads the page bag. A collection child is evaluated once per row.

## Playground

The host stores a document in memory and returns a share URL. The MAUI app renders it. [Playground](docs/playground.md) says how to run them.

## Docs

- [Architecture](docs/architecture.md) is the packages, the three JSON values, and what the host owns.
- [Getting started](docs/getting-started.md) is the template, data, and a second page.
- [Document model](docs/document-model.md) is the node, templates, cases, expressions, literals, and custom properties.
- [Runtime](docs/runtime.md) is `ForgeView`, the cache, the validator, the debug hook, tokens, and errors.
- [Motion](docs/motion.md) is the adapter that records a recipe and plays it.
- [Examples](docs/examples/README.md) are home and detail, a case list, a state switch, helpers, a form, and a custom component.
- [Reference](docs/reference.md) is the detailed builder, property, action, and sample reference.

> **Expressiveness ceiling**
>
> Reactor.Forge expressions are a fixed opcode list. `filter`, `map`, `count`, `sum`, `min`, and `max` walk an array and stop at 1000 elements.
>
> There is no loop and no user-defined function.
>
> Grouping and multi-step logic stay on the server, or in a custom component. A walk past 1000 elements fails render.

## Packages

The packages are `0.1.0-alpha.1`. The open design list is [docs/PLAN.md](docs/PLAN.md).

| Package | Version | Where it runs |
|---|---|---|
| `Reactor.Forge.Document` | 0.1.0-alpha.1 | Shared JSON shape. No MAUI and no builder. |
| `Reactor.Forge.DSL` | 0.1.0-alpha.1 | Server. The builder is `ForgeDsl`. |
| `Reactor.Forge` | 0.1.0-alpha.1 | App. `Forge` parses and renders. `ForgeView` loads a page. |
| `Reactor.Forge.Motion.DSL` | 0.1.0-alpha.1 | Server, optional. Records a Reactor.Motion recipe. |
| `Reactor.Forge.Motion` | 0.1.0-alpha.1 | App, optional. Plays that recipe through `Reactor.Motion`. |

MIT. See [LICENSE](LICENSE).
