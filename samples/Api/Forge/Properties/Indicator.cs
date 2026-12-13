using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// IndicatorTemplate is a box. Count is 4, so the view draws four boxes. CornerRadius on each box is 8, 0, 8, 0, so the left corners are round and the right corners are square.
/// </summary>
internal static class Indicator
{
    internal const string Version = "properties-indicator";

    internal const string Title = "Indicator";

    internal const string Note = "IndicatorTemplate is a box. Count is 4, so the view draws four boxes. CornerRadius on each box is 8, 0, 8, 0, so the left corners are round and the right corners are square.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/indicator", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetPropertiesIndicator");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .IndicatorView()
            .Count(4)
            .IndicatorTemplate(ForgeDsl
                .BoxView()
                .Color(ExampleViews.Primary)
                .WidthRequest(12)
                .HeightRequest(12)
                .CornerRadius(8, 0, 8, 0))
            .HeightRequest(40)
            .HStart();
    }
}
