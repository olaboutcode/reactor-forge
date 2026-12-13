using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Compares the path title with the literal One. The data document sets title to the text One, so both sides are One.
/// </summary>
internal static class Eq
{
    internal const string Version = "expressions-eq";

    internal const string Title = "Eq";

    internal const string Note = "Compares the path title with the literal One. The data document sets title to the text One, so both sides are One.";

    internal const string Dsl = """
        ForgeDsl.Eq(
            ForgeDsl.Path("title"),
            ForgeDsl.Lit("One"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/eq")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/eq", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsEq");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("One")),
            ("path title", ForgeDsl.Path("title")), ("literal One", ForgeDsl.Lit("One")));
    }
}
