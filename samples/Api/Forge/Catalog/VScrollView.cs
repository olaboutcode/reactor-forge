using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The vertical scroll view is 220 tall. Scroll down through the tiles.
/// </summary>
internal static class VScrollView
{
    internal const string Version = "catalog-v-scroll-view";

    internal const string Title = "Vertical scroll";

    internal const string Note = "The vertical scroll view is 220 tall. Scroll down through the tiles.";

    internal const string Dsl = """
        ForgeDsl
            .VScrollView(
                ForgeDsl
                    .VStack(
                        ForgeDsl
                            .Label(ForgeDsl.Lit("Scroll down."))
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
                            .HorizontalOptions(LayoutOptions.Center),
                        ForgeDsl
                            .VStack(
                                ForgeDsl
                                    .BoxView()
                                    .Color("#2B0B98")
                                    .HeightRequest(64)
                                    .WidthRequest(64)
                                    .CornerRadius(12),
                                ForgeDsl
                                    .Label(ForgeDsl.Lit("Three"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center))
                    .Spacing(16)
                    .Padding(24)
                    .BackgroundColor("#F7F5F2")
                    .VStart())
            .HeightRequest(220)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/v-scroll-view");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/v-scroll-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogVScrollView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VScrollView(CatalogViews.PaperStack(
                ExampleViews.Note("Scroll down."),
                CatalogViews.Tile(ExampleViews.Primary, "One"),
                CatalogViews.Tile(ExampleViews.Magenta, "Two"),
                CatalogViews.Tile(ExampleViews.Tertiary, "Three")))
            .HeightRequest(220)
            .VStart();
    }
}
