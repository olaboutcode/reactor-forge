using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// The scroll view is 240 tall. The column inside is taller, so the column scrolls.
/// </summary>
internal static class ScrollView
{
    internal const string Version = "catalog-scroll-view";

    internal const string Title = "Scroll view";

    internal const string Note = "The scroll view is 240 tall. The column inside is taller, so the column scrolls.";

    internal const string Dsl = """
        ForgeDsl
            .ScrollView(
                ForgeDsl
                    .VStack(
                        ForgeDsl
                            .Label(ForgeDsl.Lit("Scroll the column."))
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
                            .HorizontalOptions(LayoutOptions.Center))
                    .Spacing(16)
                    .Padding(24)
                    .BackgroundColor("#F7F5F2")
                    .VStart())
            .HeightRequest(240)
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/scroll-view");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/scroll-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogScrollView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .ScrollView(CatalogViews.PaperStack(
                ExampleViews.Note("Scroll the column."),
                CatalogViews.Tile(ExampleViews.Primary, "One"),
                CatalogViews.Tile(ExampleViews.Magenta, "Two"),
                CatalogViews.Tile(ExampleViews.Tertiary, "Three"),
                CatalogViews.Tile(CatalogViews.PrimaryDark, "Four")))
            .HeightRequest(240)
            .VStart();
    }
}
