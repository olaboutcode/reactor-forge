using ReactorForge.DSL;

namespace Server.Forge.When;

/// <summary>
/// State switches on kind. One is article, Two is audio, and Three is other.
/// </summary>
internal static class RowSwitch
{
    internal const string Title = "Row switch";

    internal const string Note = "This vStack sets items to rows, so its child is the row. State switches on kind. One is article and shows the first case. Two is audio and shows the second. Three is other, so the default shows.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .State("kind")
                    .Case(
                        "article",
                        ForgeDsl
                            .Label(ForgeDsl.Concat(
                                ForgeDsl.Lit("Article. kind is "),
                                ForgeDsl.Path("kind"),
                                ForgeDsl.Lit(". title is "),
                                ForgeDsl.Path("title")))
                            .FontSize(22))
                    .Case(
                        "audio",
                        ForgeDsl
                            .Label(ForgeDsl.Concat(
                                ForgeDsl.Lit("Audio. kind is "),
                                ForgeDsl.Path("kind"),
                                ForgeDsl.Lit(". title is "),
                                ForgeDsl.Path("title")))
                            .FontSize(22))
                    .Default(
                        ForgeDsl
                            .Label(ForgeDsl.Concat(
                                ForgeDsl.Lit("Default. kind is "),
                                ForgeDsl.Path("kind"),
                                ForgeDsl.Lit(". title is "),
                                ForgeDsl.Path("title")))
                            .FontSize(22)))
            .Items(ForgeDsl.Path("rows"))
            .Spacing(8);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/when/row-switch")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/row-switch", () => ExamplePage.Serve(Title, Note, Dsl, App, WhenData.Document, Body())).WithName("GetWhenRowSwitch");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                ForgeDsl
                    .State("kind")
                    .Case("article", WhenView.Text("Article. "))
                    .Case("audio", WhenView.Text("Audio. "))
                    .Default(WhenView.Text("Default. ")))
            .Items(ForgeDsl.Path("rows"))
            .Spacing(8);
    }
}
