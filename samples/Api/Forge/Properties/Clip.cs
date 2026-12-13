using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// Each box is 88 by 64. The clips are an ellipse, a round rectangle, and a rectangle.
/// </summary>
internal static class Clip
{
    internal const string Version = "properties-clip";

    internal const string Title = "Clip";

    internal const string Note = "Each box is 88 by 64. The first clip is an ellipse. Center is 44, 32. RadiusX is 44 and RadiusY is 32. The second clip is a round rectangle. Rect is 0, 0, 88, 64 and CornerRadius is 28, 0, 28, 0. The third clip is a rectangle. Rect is 16, 12, 56, 40, so the painted area sits inside the box.";

    internal const string Dsl = """
        ForgeDsl
            .BoxView()
            .WidthRequest(88)
            .HeightRequest(64)
            .Clip(
                new EllipseGeometry()
                    .Center(44, 32)
                    .RadiusX(44)
                    .RadiusY(32));

        ForgeDsl
            .BoxView()
            .WidthRequest(88)
            .HeightRequest(64)
            .Clip(
                new RoundRectangleGeometry()
                    .Rect(0, 0, 88, 64)
                    .CornerRadius(28, 0, 28, 0));

        ForgeDsl
            .BoxView()
            .WidthRequest(88)
            .HeightRequest(64)
            .Clip(
                new RectangleGeometry()
                    .Rect(16, 12, 56, 40));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/clip")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/clip", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesClip");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .HStack(Oval(), Ticket(), Crop())
            .Spacing(12)
            .Padding(12)
            .BackgroundColor(ExampleViews.Paper)
            .HStart();
    }

    private static ComponentNode Oval()
    {
        return ForgeDsl
            .BoxView()
            .Color(ExampleViews.Primary)
            .WidthRequest(88)
            .HeightRequest(64)
            .Clip(new EllipseGeometry().Center(44, 32).RadiusX(44).RadiusY(32));
    }

    private static ComponentNode Ticket()
    {
        return ForgeDsl
            .BoxView()
            .Color(ExampleViews.Primary)
            .WidthRequest(88)
            .HeightRequest(64)
            .Clip(new RoundRectangleGeometry().Rect(0, 0, 88, 64).CornerRadius(28, 0, 28, 0));
    }

    private static ComponentNode Crop()
    {
        return ForgeDsl
            .BoxView()
            .Color(ExampleViews.Primary)
            .WidthRequest(88)
            .HeightRequest(64)
            .Clip(new RectangleGeometry().Rect(16, 12, 56, 40));
    }
}
