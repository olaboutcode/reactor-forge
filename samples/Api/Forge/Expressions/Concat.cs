using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Joins the path left, a literal space, and the path right. left is the text Good. right is the text morning. The space line looks empty.
/// </summary>
internal static class Concat
{
    internal const string Version = "expressions-concat";

    internal const string Title = "Concat";

    internal const string Note = "Joins the path left, a literal space, and the path right. left is the text Good. right is the text morning. The space line looks empty.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/concat", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetExpressionsConcat");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Concat(
            ForgeDsl.Path("left"),
            ForgeDsl.Lit(" "),
            ForgeDsl.Path("right")),
            ("path left", ForgeDsl.Path("left")),
            ("literal space", ForgeDsl.Lit(" ")),
            ("path right", ForgeDsl.Path("right")));
    }
}
