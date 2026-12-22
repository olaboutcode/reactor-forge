using ReactorForge.DSL;

namespace Server.Forge.When;

/// <summary>
/// The article and audio cases match those rows. The default builds the row that remains.
/// </summary>
internal static class Default
{
    internal const string Title = "Default";

    internal const string Note = "One matches the article case. Two matches the audio case. Three is kind other, so the default builds that row.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Concat(
                        ForgeDsl.Lit("Article case. kind is "),
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit(". title is "),
                        ForgeDsl.Path("title")))
                    .FontSize(22)
                    .Case(ForgeDsl.Eq(
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit("article"))),
                ForgeDsl
                    .Label(ForgeDsl.Concat(
                        ForgeDsl.Lit("Audio case. kind is "),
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
            .Url("http://localhost:5257/when/default")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/default", () => ExamplePage.Serve(Title, Note, Dsl, App, WhenData.Document, Body())).WithName("GetWhenDefault");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                WhenView.Text("Article case. ").Case(WhenView.Kind("article")),
                WhenView.Text("Audio case. ").Case(WhenView.Kind("audio")),
                WhenView.Text("Default. ").Default())
            .Items(ForgeDsl.Path("rows"))
            .Spacing(8);
    }
}
