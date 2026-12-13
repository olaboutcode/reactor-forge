using ReactorForge.DSL;

namespace Api.Forge.When;

/// <summary>
/// Every child has a when. A row that matches neither when is omitted.
/// </summary>
internal static class Omitted
{
    internal const string Version = "when-omitted";

    internal const string Title = "Omitted";

    internal const string Note = "Every child below has a when. One matches the literal article. Two matches the literal audio. Three is kind other, so it matches neither when and that row is omitted.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Concat(
                        ForgeDsl.Lit("Article when. kind is "),
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit(". title is "),
                        ForgeDsl.Path("title")))
                    .FontSize(22)
                    .When(ForgeDsl.Eq(
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit("article"))),
                ForgeDsl
                    .Label(ForgeDsl.Concat(
                        ForgeDsl.Lit("Audio when. kind is "),
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit(". title is "),
                        ForgeDsl.Path("title")))
                    .FontSize(22)
                    .When(ForgeDsl.Eq(
                        ForgeDsl.Path("kind"),
                        ForgeDsl.Lit("audio"))))
            .Items("rows")
            .Spacing(8);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/when/omitted")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/omitted", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetWhenOmitted");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(
                WhenView.Text("Article when. ").When(WhenView.Kind("article")),
                WhenView.Text("Audio when. ").When(WhenView.Kind("audio")))
            .Items("rows")
            .Spacing(8);
    }
}
