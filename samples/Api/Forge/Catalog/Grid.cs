using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ColumnSpacing and RowSpacing separate the tiles. The children set no cell.
/// </summary>
internal static class Grid
{
    internal const string Version = "catalog-grid";

    internal const string Title = "Grid";

    internal const string Note = "ColumnSpacing and RowSpacing separate the tiles. The children set no cell.";

    internal const string Dsl = """
        ForgeDsl
            .Grid(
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
            .ColumnSpacing(16)
            .RowSpacing(16)
            .Padding(24)
            .BackgroundColor("#F7F5F2")
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/grid");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/grid", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogGrid");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Grid(
                CatalogViews.Tile(ExampleViews.Primary, "One"),
                CatalogViews.Tile(ExampleViews.Magenta, "Two"),
                CatalogViews.Tile(ExampleViews.Tertiary, "Three"),
                CatalogViews.Tile(CatalogViews.PrimaryDark, "Four"))
            .ColumnSpacing(16)
            .RowSpacing(16)
            .Padding(24)
            .BackgroundColor(ExampleViews.Paper)
            .VStart();
    }
}
