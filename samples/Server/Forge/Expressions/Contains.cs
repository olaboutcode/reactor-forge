using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// True when title contains n. title is One, so the label reads true.
/// </summary>
internal static class Contains
{
    internal const string Title = "Contains";

    internal const string Note = "True when title contains n. title is One, so the label reads true. The check is ordinal.";

    internal const string Dsl = """
        ForgeDsl.Contains(
            ForgeDsl.Path("title"),
            ForgeDsl.Lit("n"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/contains")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/contains", () => ExamplePage.Serve(Title, Note, Dsl, App, ExpressionData.Document, Body())).WithName("GetExpressionsContains");

    private static ComponentNode Body() => ExpressionView.Show(
        ForgeDsl.Contains(ForgeDsl.Path("title"), ForgeDsl.Lit("n")),
        ("path title", ForgeDsl.Path("title")),
        ("literal n", ForgeDsl.Lit("n")));
}
