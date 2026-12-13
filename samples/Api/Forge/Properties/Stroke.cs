using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// StrokeShape is a round rectangle. CornerRadius is 16, 0, 16, 0, so the left corners are round and the right corners are square. StrokeDashArray is 8, 4, so the stroke is a dash of 8 and a gap of 4.
/// </summary>
internal static class Stroke
{
    internal const string Version = "properties-stroke";

    internal const string Title = "Stroke";

    internal const string Note = "StrokeShape is a round rectangle. CornerRadius is 16, 0, 16, 0, so the left corners are round and the right corners are square. StrokeDashArray is 8, 4, so the stroke is a dash of 8 and a gap of 4.";

    internal const string Dsl = """
        ForgeDsl
            .Border(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Dashed"))
                    .FontSize(22)
                    .Padding(16))
            .Stroke("#512BD4")
            .StrokeThickness(2)
            .StrokeShape(new RoundRectangle().CornerRadius(16, 0, 16, 0))
            .StrokeDashArray(8, 4);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/stroke")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/stroke", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesStroke");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Border(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Dashed"))
                    .FontSize(22)
                    .TextColor(ExampleViews.Ink)
                    .Padding(16))
            .Stroke(ExampleViews.Primary)
            .StrokeThickness(2)
            .StrokeShape(new RoundRectangle().CornerRadius(16, 0, 16, 0))
            .StrokeDashArray(8, 4)
            .BackgroundColor(ExampleViews.Paper)
            .HStart();
    }
}
