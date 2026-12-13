using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Spacing puts each tile in one row.
/// </summary>
internal static class HStack
{
    internal const string Version = "catalog-h-stack";

    internal const string Title = "Horizontal stack";

    internal const string Note = "Spacing puts each tile in one row.";

    internal const string Dsl = """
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
                    .HorizontalOptions(LayoutOptions.Center))
            .Spacing(12)
            .Padding(24)
            .BackgroundColor("#F7F5F2")
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/h-stack");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/h-stack", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogHStack");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .HStack(
                CatalogViews.Tile(ExampleViews.Primary, "One"),
                CatalogViews.Tile(ExampleViews.Magenta, "Two"),
                CatalogViews.Tile(ExampleViews.Tertiary, "Three"),
                CatalogViews.Tile(CatalogViews.PrimaryDark, "Four"))
            .Spacing(12)
            .Padding(24)
            .BackgroundColor(ExampleViews.Paper)
            .VStart();
    }
}
