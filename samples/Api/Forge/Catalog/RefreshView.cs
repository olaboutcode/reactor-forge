using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The refresh view is 280 tall. A pull does not call an action.
/// </summary>
internal static class RefreshView
{
    internal const string Version = "catalog-refresh-view";

    internal const string Title = "Refresh view";

    internal const string Note = "The refresh view is 280 tall. A pull does not call an action.";

    internal const string Dsl = """
        ForgeDsl
            .RefreshView(
                ForgeDsl
                    .VStack(
                        ForgeDsl
                            .Label(ForgeDsl.Lit("Pull to refresh."))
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
                                    .Label(ForgeDsl.Lit("One"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center),
                        ForgeDsl
                            .VStack(
                                ForgeDsl
                                    .BoxView()
                                    .Color("#D600AA")
                                    .HeightRequest(64)
                                    .WidthRequest(64)
                                    .CornerRadius(12),
                                ForgeDsl
                                    .Label(ForgeDsl.Lit("Two"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center))
                    .Spacing(16)
                    .Padding(24)
                    .BackgroundColor("#F7F5F2")
                    .VStart())
            .HeightRequest(280)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/refresh-view");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/refresh-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogRefreshView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .RefreshView(
                CatalogViews.PaperStack(
                    ExampleViews.Note("Pull to refresh."),
                    CatalogViews.Tile(ExampleViews.Primary, "One"),
                    CatalogViews.Tile(ExampleViews.Magenta, "Two")))
            .HeightRequest(280)
            .VStart();
    }
}
