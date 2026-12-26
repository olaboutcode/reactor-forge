using ReactorForge.DSL;

namespace Server.Forge.Helpers;

/// <summary>
/// Tabs writes a button for each value and a state switch on state.section.
/// </summary>
internal static class Tabs
{
    internal const string Title = "Tabs";

    internal const string Note = "Tabs writes a button for each value and a state switch on state.section. The page starts at one, so the first tab shows One. The One and Two buttons write those values.";

    internal const string Dsl = """
        ForgeDsl
            .Tabs(
                "section",
                ForgeDsl.Tab(
                    "one",
                    "One",
                    ForgeDsl.Label(ForgeDsl.Lit("One")).FontSize(22)),
                ForgeDsl.Tab(
                    "two",
                    "Two",
                    ForgeDsl.Label(ForgeDsl.Lit("Two")).FontSize(22)))
            .State("section", "one");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/helpers/tabs");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/helpers/tabs", Handle).WithName("GetHelpersTabs");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ForgeDsl.Tabs(
                    "section",
                    ForgeDsl.Tab("one", "One", ExampleViews.Literal("One")),
                    ForgeDsl.Tab("two", "Two", ExampleViews.Literal("Two"))))
            .State("section", "one");
        return ExamplePage.Show(Title, page);
    }
}
