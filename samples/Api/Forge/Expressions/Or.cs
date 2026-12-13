using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// True when either side is true. The path ready is the boolean true. The other side compares the path title with the literal Two. title is the text One, so that comparison is false.
/// </summary>
internal static class Or
{
    internal const string Version = "expressions-or";

    internal const string Title = "Or";

    internal const string Note = "True when either side is true. The path ready is the boolean true. The other side compares the path title with the literal Two. title is the text One, so that comparison is false.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/or", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetExpressionsOr");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Or(ForgeDsl.Path("ready"), ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("Two"))),
            ("path ready", ForgeDsl.Path("ready")), ("Eq of path title and literal Two", ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("Two"))));
    }
}
