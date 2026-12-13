using ReactorForge.DSL;

namespace Api.Forge.Expressions;

/// <summary>
/// Reads the path note and uses the literal Fallback when that path is missing. note is not in the data document, so its line is empty.
/// </summary>
internal static class Coalesce
{
    internal const string Version = "expressions-coalesce";

    internal const string Title = "Coalesce";

    internal const string Note = "Reads the path note and uses the literal Fallback when that path is missing. note is not in the data document, so its line is empty.";

    internal const string Dsl = """
        ForgeDsl.Coalesce(
            ForgeDsl.Path("note"),
            ForgeDsl.Lit("Fallback"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/coalesce")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/coalesce", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetExpressionsCoalesce");

    private static ComponentNode Body()
    {
        return ExpressionView.Show(
            ForgeDsl.Coalesce(ForgeDsl.Path("note"), ForgeDsl.Lit("Fallback")),
            ("path note", ForgeDsl.Path("note")), ("literal Fallback", ForgeDsl.Lit("Fallback")));
    }
}
