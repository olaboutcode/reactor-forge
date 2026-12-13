using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// CornerRadius on the box is 28, 0, 0, 28. Those numbers are top left, top right, bottom left, and bottom right. The top left corner and the bottom right corner are round. The other two corners are square. Visual is Default.
/// </summary>
internal static class CornerRadius
{
    internal const string Version = "properties-corner-radius";

    internal const string Title = "Corner radius";

    internal const string Note = "CornerRadius on the box is 28, 0, 0, 28. Those numbers are top left, top right, bottom left, and bottom right. The top left corner and the bottom right corner are round. The other two corners are square. Visual is Default.";

    internal const string Dsl = """
        ForgeDsl
            .BoxView()
            .Color("#512BD4")
            .HeightRequest(80)
            .WidthRequest(160)
            .CornerRadius(28, 0, 0, 28);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/corner-radius")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/corner-radius", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetPropertiesCornerRadius");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .BoxView()
            .Color(ExampleViews.Primary)
            .HeightRequest(80)
            .WidthRequest(160)
            .CornerRadius(28, 0, 0, 28)
            .Visual(VisualMarker.Default)
            .HStart();
    }
}
