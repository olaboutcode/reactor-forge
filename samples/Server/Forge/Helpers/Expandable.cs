using ReactorForge.DSL;

namespace Server.Forge.Helpers;

/// <summary>
/// Expandable toggles state.open. The page starts closed.
/// </summary>
internal static class Expandable
{
    internal const string Title = "Expandable";

    internal const string Note = "Expandable writes a button and a state switch on state.open. The page starts closed, so the body is hidden. The button writes Not of that path. The first tap stores true and shows the body. The next tap stores false.";

    internal const string Dsl = """
        ForgeDsl
            .Expandable(
                "open",
                "Details",
                ForgeDsl.Label(ForgeDsl.Lit("The body")).FontSize(22))
            .State("open", false);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/helpers/expandable");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/helpers/expandable", Handle).WithName("GetHelpersExpandable");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ForgeDsl.Expandable("open", "Details", ExampleViews.Literal("The body")))
            .State("open", value: false);
        return ExamplePage.Show(Title, page);
    }
}
