using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// True only when both sides are true. The path ready is the boolean true. The other side compares the path title with the literal One. title is the text One.
/// </summary>
internal static class And
{
    internal const string Version = "expressions-and";

    internal const string Title = "And";

    internal const string Note = "True only when both sides are true. The path ready is the boolean true. The other side compares the path title with the literal One. title is the text One.";

    internal const string Dsl = """
        ForgeDsl.And(
            ForgeDsl.Path("ready"),
            ForgeDsl.Eq(
                ForgeDsl.Path("title"),
                ForgeDsl.Lit("One")));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/and")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/and", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsAnd");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.And(ForgeDsl.Path("ready"), ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("One"))),
            ("path ready", ForgeDsl.Path("ready")), ("Eq of path title and literal One", ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("One"))));
    }
}
