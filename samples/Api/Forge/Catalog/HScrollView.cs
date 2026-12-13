using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The horizontal scroll view is 120 tall. Scroll across the tiles.
/// </summary>
internal static class HScrollView
{
    internal const string Version = "catalog-h-scroll-view";

    internal const string Title = "Horizontal scroll";

    internal const string Note = "The horizontal scroll view is 120 tall. Scroll across the tiles.";

    internal const string Dsl = """
        ForgeDsl
            .HScrollView(
                ForgeDsl
                    .HStack(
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
                            .HorizontalOptions(LayoutOptions.Center),
                        ForgeDsl
                            .VStack(
                                ForgeDsl
                                    .BoxView()
                                    .Color("#AC99EA")
                                    .HeightRequest(64)
                                    .WidthRequest(64)
                                    .CornerRadius(12),
                                ForgeDsl
                                    .Label(ForgeDsl.Lit("Four"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center),
                        ForgeDsl
                            .VStack(
                                ForgeDsl
                                    .BoxView()
                                    .Color("#DFD8F7")
                                    .HeightRequest(64)
                                    .WidthRequest(64)
                                    .CornerRadius(12),
                                ForgeDsl
                                    .Label(ForgeDsl.Lit("Five"))
                                    .FontSize(12)
                                    .TextColor("#1C1C1E")
                                    .HorizontalTextAlignment(TextAlignment.Center))
                            .Spacing(8)
                            .HorizontalOptions(LayoutOptions.Center))
                    .Spacing(12)
                    .Padding(24))
            .HeightRequest(120)
            .BackgroundColor("#F7F5F2")
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/h-scroll-view");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/h-scroll-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogHScrollView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .HScrollView(
                ForgeDsl
                    .HStack(
                        CatalogViews.Tile(ExampleViews.Primary, "One"),
                        CatalogViews.Tile(ExampleViews.Magenta, "Two"),
                        CatalogViews.Tile(ExampleViews.Tertiary, "Three"),
                        CatalogViews.Tile(CatalogViews.PrimaryDark, "Four"),
                        CatalogViews.Tile(CatalogViews.Secondary, "Five"))
                    .Spacing(12)
                    .Padding(24))
            .HeightRequest(120)
            .BackgroundColor(ExampleViews.Paper)
            .VStart();
    }
}
