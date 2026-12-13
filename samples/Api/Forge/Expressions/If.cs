using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Reads the path ready and returns one of two literals. ready is the boolean true, so the result is the literal Yes. The other literal is No.
/// </summary>
internal static class If
{
    internal const string Version = "expressions-if";

    internal const string Title = "If";

    internal const string Note = "Reads the path ready and returns one of two literals. ready is the boolean true, so the result is the literal Yes. The other literal is No.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/if", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetExpressionsIf");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.If(
            ForgeDsl.Path("ready"),
            ForgeDsl.Lit("Yes"),
            ForgeDsl.Lit("No")),
            ("path ready", ForgeDsl.Path("ready")),
            ("literal Yes", ForgeDsl.Lit("Yes")),
            ("literal No", ForgeDsl.Lit("No")));
    }
}
