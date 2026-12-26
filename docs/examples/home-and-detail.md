# Home and detail

Two pages in one document. Open pushes `detail`. Back asks the host to pop. The view reports the navigation and keeps no history.

## Server

```csharp
using ReactorForge.Document;
using ReactorForge.DSL;

var document = ForgeDsl.Document()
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
        "Detail");
```

`title` and `body` are paths. `Open` and `Back` are literals in the structure. The page titles `Home` and `Detail` are for pages the host already owns.

## Data

```json
{ "title": "One", "body": "The note for One." }
```

## App

```csharp
using System.Text.Json.Nodes;
using ReactorForge;

new ForgeView()
    .Url("http://localhost:5080/forge")
    .Data(JsonNode.Parse("""{ "title": "One", "body": "The note for One." }""")!)
    .Page("home")
    .OnTitle(title =>
    {
        // Home, then Detail.
    })
    .OnNavigation(navigation =>
    {
        if (navigation is ShowPage page)
        {
            // page.Page is detail. Push a host page that sets ForgeView.Page to it.
        }
        else if (navigation is GoBack)
        {
            // Pop the host stack.
        }
    });
```

`Presentation.Sheet` is the other presentation. The host chooses the transition. The view does not load a url and does not push by itself. See [Getting started](../getting-started.md#a-second-page).
