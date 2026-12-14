using ReactorForge.DSL;

namespace Api.Forge.CustomComponents;

/// <summary>
/// The app registers indicator. The value is models, and the data document supplies the four slides. A dot or a swipe selects that slide.
/// </summary>
internal static class IndicatorEndpoint
{
    internal const string Version = "indicator";

    internal const string Title = "Indicator";

    internal const string Note = "The app registers indicator. The value is models, and the data document supplies the four slides. A dot or a swipe selects that slide.";

    internal const string Dsl = """
        ForgeDsl
            .Component("indicator")
            .Value(ForgeDsl.Path("models"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/indicator")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/indicator", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetIndicator");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Component("indicator")
            .Value(ForgeDsl.Path("models"));
    }
}
