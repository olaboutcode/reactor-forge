using ReactorForge.DSL;

namespace Server.Forge.When;

/// <summary>
/// The first case that is true builds the row. The default matches the rows that remain.
/// </summary>
internal static class Matched
{
    internal const string Title = "Matched";

    internal const string Note = "This vStack sets items to rows, so its children are prototypes. The first case that is true builds the row. The default matches the rows that remain. One is kind article and uses the first child. Two is kind audio and uses the second. Three is kind other, so it uses the default.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Concat(
                        ForgeDsl.Lit("First case. kind is "),
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit(". title is "),
                        ForgeDsl.Path("title")))
                    .FontSize(22)
                    .Case(ForgeDsl.Eq(
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit("article"))),
                ForgeDsl
                    .Label(ForgeDsl.Concat(
                        ForgeDsl.Lit("Second case. kind is "),
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit(". title is "),
                        ForgeDsl.Path("title")))
                    .FontSize(22)
                    .Case(ForgeDsl.Eq(
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit("audio"))),
                ForgeDsl
                    .Label(ForgeDsl.Concat(
                        ForgeDsl.Lit("Default. kind is "),
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit(". title is "),
                        ForgeDsl.Path("title")))
                    .FontSize(22)
                    .Default())
            .Items(ForgeDsl.Path("rows"))
            .Spacing(8);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/when/matched")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/matched", () => ExamplePage.Serve(Title, Note, Dsl, App, WhenData.Document, Body())).WithName("GetWhenMatched");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                WhenView.Text("First case. ").Case(WhenView.Kind("article")),
                WhenView.Text("Second case. ").Case(WhenView.Kind("audio")),
                WhenView.Text("Default. ").Default())
            .Items(ForgeDsl.Path("rows"))
            .Spacing(8);
    }
}
