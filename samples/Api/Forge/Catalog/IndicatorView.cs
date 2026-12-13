using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ItemsSource is One, Two, Three, and Four. Each indicator is a box. IndicatorColor is muted and SelectedIndicatorColor is the primary color. A tap selects that box.
/// </summary>
internal static class IndicatorView
{
    internal const string Version = "catalog-indicator-view";

    internal const string Title = "Indicator view";

    internal const string Note = "ItemsSource is One, Two, Three, and Four. Each indicator is a box. IndicatorColor is muted and SelectedIndicatorColor is the primary color. A tap selects that box.";

    internal const string Dsl = """
        ForgeDsl
            .IndicatorView()
            .ItemsSource("One,Two,Three,Four")
            .IndicatorColor("#8E8E93")
            .SelectedIndicatorColor("#512BD4")
            .IndicatorTemplate(
                ForgeDsl
                    .Border()
                    .WidthRequest(16)
                    .HeightRequest(16)
                    .Padding(0)
                    .StrokeThickness(0)
                    .StrokeShape(new RoundRectangle().CornerRadius(8, 0, 8, 0)))
            .HeightRequest(44)
            .Margin(24)
            .HStart()
            .VStart();
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/indicator-view");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/indicator-view", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCatalogIndicatorView");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .IndicatorView()
            .ItemsSource("One,Two,Three,Four")
            .IndicatorColor(ExampleViews.Muted)
            .SelectedIndicatorColor(ExampleViews.Primary)
            .IndicatorTemplate(ForgeDsl
                .Border()
                .WidthRequest(16)
                .HeightRequest(16)
                .Padding(0)
                .StrokeThickness(0)
                .StrokeShape(new RoundRectangle().CornerRadius(8, 0, 8, 0)))
            .HeightRequest(44)
            .Margin(24)
            .HStart()
            .VStart();
    }
}
