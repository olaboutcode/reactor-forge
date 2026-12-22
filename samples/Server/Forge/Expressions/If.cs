using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Reads the path ready and returns one of two literals. ready is the boolean true, so the result is the literal Yes. The other literal is No.
/// </summary>
internal static class If
{
    internal const string Title = "If";

    internal const string Note = "Reads the path ready and returns one of two literals. ready is the boolean true, so the result is the literal Yes. The other literal is No.";

    internal const string Dsl = """
        ForgeDsl.If(
            ForgeDsl.Path("ready"),
            ForgeDsl.Lit("Yes"),
            ForgeDsl.Lit("No"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/if")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/if", () => ExamplePage.Serve(Title, Note, Dsl, App, ExpressionData.Document, Body())).WithName("GetExpressionsIf");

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
