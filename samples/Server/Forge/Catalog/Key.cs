using ReactorForge.DSL;

namespace Server.Forge.Catalog;

/// <summary>
/// Key is id. Each row shows that id and the title. Open shows ada, grace, and lin. Later shows noor and ada, and ada keeps its row.
/// </summary>
internal static class Key
{
    internal const string Title = "Key";

    internal const string Note = "Key is id. Each row shows that id and the title. Open shows ada, grace, and lin. Later shows noor and ada, and ada keeps its row.";

    internal const string Dsl = """
        ForgeDsl.HStack(
            ForgeDsl.Label(ForgeDsl.Lit("id")).FontSize(13).TextColor("#8E8E93").WidthRequest(88),
            ForgeDsl.Label(ForgeDsl.Lit("title")).FontSize(13).TextColor("#8E8E93"))
        .Spacing(16)
        .Padding(16, 0);

        ForgeDsl
            .CollectionView(
                ForgeDsl.Path("rows"),
                ForgeDsl.HStack(
                    ForgeDsl.Label(ForgeDsl.Path("id")).FontSize(22).WidthRequest(88),
                    ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22))
                .Spacing(16)
                .Padding(16, 8))
            .Key(ForgeDsl.Path("id"))
            .Id("rows");

        ForgeDsl
            .Button(ForgeDsl.Lit("Open"))
            .On("tap", ForgeDsl.Intent("open"));

        ForgeDsl
            .Button(ForgeDsl.Lit("Later"))
            .On("tap", ForgeDsl.Intent("later"));
        """;

    internal const string Data = """
        open
        {
          "rows": [
            { "id": "ada", "title": "Ada" },
            { "id": "grace", "title": "Grace" },
            { "id": "lin", "title": "Lin" }
          ]
        }

        later
        {
          "rows": [
            { "id": "noor", "title": "Noor" },
            { "id": "ada", "title": "Ada later" }
          ]
        }
        """;

    internal const string App = """
        var data = open;

        new ForgeView()
            .Url("http://localhost:5257/catalog/key")
            .Data(data)
            .OnIntent(intent =>
            {
                if (intent is NamedIntent { Name: "open" })
                {
                    data = open;
                }

                if (intent is NamedIntent { Name: "later" })
                {
                    data = later;
                }
            });
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/key", () => ExamplePage.Serve(Title, Note, Dsl, App, Data, Body())).WithName("GetCatalogKey");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
                Columns(Caption("id"), Caption("title")),
                ForgeDsl.CollectionView(ForgeDsl.Path("rows"), Columns(Cell("id"), TitleValue()).Padding(16, 8))
                    .Key(ForgeDsl.Path("id"))
                    .Id("rows")
                    .HeightRequest(220)
                    .BackgroundColor(ExampleViews.Paper)
                    .VStart(),
                ForgeDsl.HStack(
                        ExampleViews.Button("Open").On("tap", ForgeDsl.Intent("open")),
                        ExampleViews.Button("Later").On("tap", ForgeDsl.Intent("later")))
                    .Spacing(12))
            .Spacing(16);
    }

    private static ComponentNode Columns(ComponentNode id, ComponentNode title) =>
        ForgeDsl.HStack(id, title).Spacing(16).Padding(16, 0);

    private static ComponentNode Caption(string text) =>
        ForgeDsl.Label(ForgeDsl.Lit(text)).FontSize(13).TextColor(ExampleViews.Muted).WidthRequest(88);

    private static ComponentNode Cell(string path) =>
        ExampleViews.Value(path).WidthRequest(88);

    private static ComponentNode TitleValue() =>
        ExampleViews.Value("title").LineBreakMode(LineBreakMode.NoWrap);
}
