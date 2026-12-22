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

`ForgeClient/MauiProgram.cs` registers `ConfigureDocumentValidator`. The template hook accepts a document whose JSON contains `"home"` and whose pages include `home`. Rename that page and update the hook with it. A hook that returns `false` draws nothing. The message is `The document was rejected.`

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
using ReactorForge.DSL;

app.MapGet("/forge", () =>
    ForgeDsl.Document()
        .Page(
            "home",
            ForgeDsl.VStack(
                ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22),
                ForgeDsl.Button(ForgeDsl.Lit("Open"))
                    .On("tap", ForgeDsl.Navigate("detail", Presentation.Push)))
                .Spacing(12)
                .Padding(24),
            "Home")
        .Page(
            "detail",
            ForgeDsl.VStack(
                ForgeDsl.Label(ForgeDsl.Path("body")),
                ForgeDsl.Button(ForgeDsl.Lit("Back"))
                    .On("tap", ForgeDsl.Back()))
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
