# Reactor.Forge

Server-driven UI for [MauiReactor](https://github.com/adospace/reactorui-maui).

`ForgeDsl` builds a component tree. A component has a name, an optional value path, child components, and the other fields in `docs/PLAN.md`. Empty fields are omitted from JSON. `Forge.Parse` reads that payload and `Forge.Render` turns it into a MauiReactor node. Values are not evaluated yet. The primitive vocabulary is not defined yet.

## Layout

| Path | Role |
|---|---|
| `src/ReactorForge.DSL` | Packable server DSL. Assembly `Reactor.Forge.DSL`. |
| `src/ReactorForge` | Packable MAUI client. Assembly `Reactor.Forge`. |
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

The API listens on `http://localhost:5257` and `https://localhost:7293`. `GET /forge` returns a `page` whose label value is the path `document.title`. The host references `ReactorForge.DSL`, not the MAUI client.

`net11.0` is the design-time target. Android, iOS, and Mac Catalyst are the app targets on this machine. Windows is included when the build runs on Windows.

## License

MIT. See [LICENSE](LICENSE).
