using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Reads title on each row. The result is the strings One, Two, and Three. lines draws each string.
/// </summary>
internal static class Map
{
    internal const string Title = "Map";

    internal const string Note = "map reads title on each element of rows. The result is the strings One, Two, and Three. lines draws each string.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("titles")).FontSize(13),
            ForgeDsl.Component("lines").Value(
                ForgeDsl.Map(ForgeDsl.Path("rows"), ForgeDsl.Path("title"))));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/expressions/map")
            .Data(data);
        """;

    internal static void Route(IEndpointRouteBuilder routes) => routes.MapGet("/expressions/map", () => ExamplePage.Serve(Title, Note, Dsl, App, WalkData.Document, Body())).WithName("GetExpressionsMap");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                ForgeDsl.Label(ForgeDsl.Lit("titles")).FontSize(13).TextColor(ExampleViews.Muted),
                ForgeDsl.Component("lines").Value(ForgeDsl.Map(ForgeDsl.Path("rows"), ForgeDsl.Path("title"))))
            .Spacing(2);
    }
}
