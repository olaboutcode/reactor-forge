using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Flips the path ready. ready is the boolean true.
/// </summary>
internal static class Not
{
    internal const string Version = "expressions-not";

    internal const string Title = "Not";

    internal const string Note = "Flips the path ready. ready is the boolean true.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/not", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetExpressionsNot");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Not(ForgeDsl.Path("ready")),
            ("path ready", ForgeDsl.Path("ready")));
    }
}
