using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ContentView hosts one child.
/// </summary>
internal static class ContentView
{
    internal const string Version = "catalog-content-view";

    internal const string Title = "Content view";

    internal const string Note = "ContentView hosts one child.";

    internal const string Dsl = """
        ForgeDsl
            .ContentView(
                ForgeDsl
                    .VStack(
                        ForgeDsl
                            .Label(ForgeDsl.Lit("One child."))
                            .FontSize(16)
                            .TextColor("#8E8E93"),
                        ForgeDsl
                            .VStack(
                                ForgeDsl
                                    .BoxView()
                                    .Color("#512BD4")
                                    .HeightRequest(64)
                                    .WidthRequest(64)
                                    .CornerRadius(12),
                                ForgeDsl
                                    .Label(ForgeDsl.Lit("Hosted"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center))
                    .Spacing(16)
                    .Padding(24)
                    .BackgroundColor("#F7F5F2")
                    .VStart())
            .Padding(8)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/content-view");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/content-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogContentView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .ContentView(
                CatalogViews.PaperStack(
                    ExampleViews.Note("One child."),
                    CatalogViews.Tile(ExampleViews.Primary, "Hosted")))
            .Padding(8)
            .VStart();
    }
}
