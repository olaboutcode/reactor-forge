using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// Stroke is the primary color, 1 thick, with a round rectangle of radius 16 and a dash of 8, 4.
/// </summary>
internal static class Border
{
    internal const string Version = "catalog-border";

    internal const string Title = "Border";

    internal const string Note = "Stroke is the primary color, 1 thick, with a round rectangle of radius 16 and a dash of 8, 4.";

    internal const string Dsl = """
        ForgeDsl
            .Border(
                ForgeDsl
                    .VStack(
                        ForgeDsl
                            .Label(ForgeDsl.Lit("Inside the stroke."))
                            .FontSize(16)
                            .TextColor("#8E8E93"),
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
                                    .HorizontalOptions(LayoutOptions.Center))
                            .Spacing(16))
                    .Spacing(16)
                    .Padding(24)
                    .BackgroundColor("#F7F5F2")
                    .VStart())
            .Stroke("#512BD4")
            .StrokeThickness(1)
            .StrokeShape(new RoundRectangle().CornerRadius(16))
            .StrokeDashArray(8, 4)
            .Padding(8)
            .Margin(24)
            .BackgroundColor("#F7F5F2")
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/border");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/border", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogBorder");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Border(
                CatalogViews.PaperStack(
                    ExampleViews.Note("Inside the stroke."),
                    CatalogViews.RowOfTiles()))
            .Stroke(ExampleViews.Primary)
            .StrokeThickness(1)
            .StrokeShape(new RoundRectangle().CornerRadius(16))
            .StrokeDashArray(8, 4)
            .Padding(8)
            .Margin(24)
            .BackgroundColor(ExampleViews.Paper)
            .VStart();
    }
}
