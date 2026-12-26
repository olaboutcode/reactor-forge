# Getting started

The template creates `ForgeClient` and `ForgeServer`. The server returns one document. The client hosts a `ForgeView` at that URL.

## The template

From the repository:

```bash
dotnet new install templates
dotnet new reactor-forge
```

`ForgeServer` references `Reactor.Forge.DSL`. It does not reference MAUI or MauiReactor. `ForgeClient` references `Reactor.Forge` and calls `UseReactorForge`.

`ForgeServer/Program.cs` listens on `http://localhost:5080` and returns one page:

```csharp
using ReactorForge.DSL;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/forge", () => ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Lit("Hello"))));

app.Run("http://localhost:5080");
```

`ForgeClient/App.cs` loads that address. The document has one page, so the page name can be omitted:

```csharp
ContentPage(new ForgeView().Url("http://localhost:5080/forge"));
```

`ForgeClient/MauiProgram.cs` registers the optional hooks on `UseReactorForge`.

- `ConfigureClient` is where the host sets a base address or a default header. The client already times out after 10 seconds.
- `ConfigureCache` uses `CacheFirst`. No store is set, so the structure JSON goes in `ForgeFileCacheStore`. Replace the policy or the store when the host wants something else.
- `ConfigureDocumentValidator` returns true. Replace it with the check the host owns. A hook that returns `false` draws nothing. The message is `The document was rejected.`
- `ConfigureTokens` passes an empty map. Add a name and a literal, and return the map. A `token` name reads that literal.
- `ConfigureDebug` writes the event to the debug output in a debug build. A re-render is `RenderStarted` and its reason. A failure is `RenderFailed`. A release build leaves that callback off.

`ConfigureMotion` lives on `Reactor.Forge.Motion`. The template does not reference that package.

Run the server with `dotnet run --project ForgeServer`, then run `ForgeClient`. The label reads Hello.

`Lit` writes those characters into the structure. `Path` reads a key from the data document. `Label(Path("title"))` reads `title`. It does not write the characters title. See [Document model](document-model.md#local-literals).

## A document that reads data

Return a path, and pass the data document from the client.

```csharp
app.MapGet("/forge", () =>
    ForgeDsl.Document().Page(
        "home",
        ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22),
        "Home"));
```

```csharp
ContentPage(
    new ForgeView()
        .Url("http://localhost:5080/forge")
        .Data(JsonNode.Parse("""{ "title": "One" }""")!)
        .Page("home"));
```

The structure can change on the server without an app build. The words stay in the data document.

## A second page

Add the page on the server. A button calls `Navigate`. `Back` asks the host to pop. The view reports both and keeps no history.

```csharp
using ReactorForge.Document;
using ReactorForge.DSL;

app.MapGet("/forge", () =>
    ForgeDsl.Document()
        .Page(
            "home",
            ForgeDsl.VStack(
                ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22),
                ForgeDsl.Button(ForgeDsl.Lit("Open"))
                    .OnTap(ForgeDsl.Navigate("detail", Presentation.Push)))
                .Spacing(12)
                .Padding(24),
            "Home")
        .Page(
            "detail",
            ForgeDsl.VStack(
                ForgeDsl.Label(ForgeDsl.Path("body")),
                ForgeDsl.Button(ForgeDsl.Lit("Back"))
                    .OnTap(ForgeDsl.Back()))
                .Spacing(12)
                .Padding(24),
            "Detail"));
```

```csharp
using System.Text.Json.Nodes;
using ReactorForge;

new ForgeView()
    .Url("http://localhost:5080/forge")
    .Data(JsonNode.Parse("""{ "title": "One", "body": "The note for One." }""")!)
    .Page("home")
    .OnNavigation(navigation =>
    {
        if (navigation is ShowPage page)
        {
            // Push a host page whose ForgeView uses page.Page.
        }
        else if (navigation is GoBack)
        {
            // Pop the host stack.
        }
    });
```

`page.Page` is `detail` after Open, together with `page.Row`, `page.State`, and `page.Presentation`. The host pushes that page or presents it as a modal. `Presentation.Push` and `Presentation.Sheet` are the two names. The view does not choose the transition.

The same pattern is written out in [Home and detail](examples/home-and-detail.md). Actions, urls, and named intents are in the [reference](reference.md#actions).
