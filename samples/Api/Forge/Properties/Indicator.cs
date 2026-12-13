using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// ItemsSource is One, Two, Three, and Four. Each indicator is a box. IndicatorColor is muted and SelectedIndicatorColor is the primary color. A tap selects that box.
/// </summary>
internal static class Indicator
{
    internal const string Version = "properties-indicator";

    internal const string Title = "Indicator";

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
                    .StrokeShape(new RoundRectangle().CornerRadius(8, 0, 8, 0)));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/indicator")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/indicator", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesIndicator");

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
            .HStart();
    }
}
