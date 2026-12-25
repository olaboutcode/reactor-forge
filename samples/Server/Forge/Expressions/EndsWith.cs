using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// True when title ends with ne. title is One, so the label reads true.
/// </summary>
internal static class EndsWith
{
    internal const string Title = "Ends with";

    internal const string Note = "True when title ends with ne. title is One, so the label reads true. The check is ordinal.";

    internal const string Dsl = """
        ForgeDsl.EndsWith(
            ForgeDsl.Path("title"),
            ForgeDsl.Lit("ne"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/ends-with")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/ends-with", () => ExamplePage.Serve(Title, Note, Dsl, App, ExpressionData.Document, Body())).WithName("GetExpressionsEndsWith");

    private static ComponentNode Body() => ExpressionView.Show(
        ForgeDsl.EndsWith(ForgeDsl.Path("title"), ForgeDsl.Lit("ne")),
        ("path title", ForgeDsl.Path("title")),
        ("literal ne", ForgeDsl.Lit("ne")));
}
