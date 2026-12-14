using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// The app registers indicator. It draws the four slides and one image dot per slide. A dot or a swipe selects that slide.
/// </summary>
internal static class Indicator
{
    internal const string Version = "indicator";

    internal const string Title = "Indicator";

    internal const string Note = "The app registers indicator. It draws the four slides and one image dot per slide. A dot or a swipe selects that slide.";

    internal const string Dsl = """
        ForgeDsl
            .Component("indicator");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/indicator");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/indicator", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetIndicator");

    private static ComponentNode Body() => ForgeDsl.Component("indicator");
}
