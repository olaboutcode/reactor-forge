using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// title is two spaces, Hello, and two spaces. toLower, toUpper, trim, length, substring, and replace read that text.
/// </summary>
internal static class Text
{
    internal const string Title = "Text";

    internal const string Note = "title is two spaces, Hello, and two spaces. toLower reads that in lowercase. toUpper reads it in uppercase. trim reads Hello. length reads 9. substring from 2 for 5 reads Hello. replace of l with L reads the same text with those letters in uppercase.";

    internal const string Document = """
        { "title": "  Hello  " }
        """;

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("toLower")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.ToLower(ForgeDsl.Path("title"))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("toUpper")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.ToUpper(ForgeDsl.Path("title"))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("trim")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Trim(ForgeDsl.Path("title"))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("length")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Length(ForgeDsl.Path("title"))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("substring")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Substring(ForgeDsl.Path("title"), ForgeDsl.Lit(2), ForgeDsl.Lit(5))).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("replace")).FontSize(13),
            ForgeDsl.Label(ForgeDsl.Replace(ForgeDsl.Path("title"), ForgeDsl.Lit("l"), ForgeDsl.Lit("L"))).FontSize(22));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/text")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/text", () => ExamplePage.Serve(Title, Note, Dsl, App, Document, Body())).WithName("GetExpressionsText");

    private static ComponentNode Body() => ForgeDsl
        .VStack(
            ExpressionView.Line("toLower", ForgeDsl.ToLower(ForgeDsl.Path("title"))),
            ExpressionView.Line("toUpper", ForgeDsl.ToUpper(ForgeDsl.Path("title"))),
            ExpressionView.Line("trim", ForgeDsl.Trim(ForgeDsl.Path("title"))),
            ExpressionView.Line("length", ForgeDsl.Length(ForgeDsl.Path("title"))),
            ExpressionView.Line("substring", ForgeDsl.Substring(ForgeDsl.Path("title"), ForgeDsl.Lit(2), ForgeDsl.Lit(5))),
            ExpressionView.Line("replace", ForgeDsl.Replace(ForgeDsl.Path("title"), ForgeDsl.Lit("l"), ForgeDsl.Lit("L"))))
        .Spacing(8);
}
