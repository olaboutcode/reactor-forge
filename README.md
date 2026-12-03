# Reactor.Forge

Server-driven UI for [MauiReactor](https://github.com/adospace/reactorui-maui).

`Reactor.Forge.DSL` is the C# API the server uses to build a component tree. `Reactor.Forge` is the MAUI client that will render it. The component vocabulary is not defined yet.

## Layout

| Path | Role |
|---|---|
| `src/ReactorForge.DSL` | Packable server DSL. Assembly `Reactor.Forge.DSL`. |
| `src/ReactorForge` | Packable MAUI client. Assembly `Reactor.Forge`. |
| `samples/Sample` | MauiReactor sample app. |
| `samples/Api` | ASP.NET Core host. Uses the language. Not a package. |
| `tests/ReactorForge.Tests` | xUnit tests. `net11.0`. |
| `ReactorForge.slnx` | Solution. |
| `Directory.Packages.props` | Central package versions. |

## Building

Install the .NET 11 SDK and the MAUI workload, then test the library.

```
dotnet workload install maui
dotnet test tests/ReactorForge.Tests/ReactorForge.Tests.csproj
dotnet run --project samples/Api
```

The API listens on `http://localhost:5257` and `https://localhost:7293`. `GET /forge` returns a `page` component. The host references `ReactorForge.DSL`, not the MAUI client.

`net11.0` is the design-time target. Android, iOS, and Mac Catalyst are the app targets on this machine. Windows is included when the build runs on Windows.

## License

MIT. See [LICENSE](LICENSE).
