using ReactorForge.DSL;

namespace Api.Forge.When;

/// <summary>
/// This label compares the path kind with the literal audio. kind is article, so the when is false and the label is not rendered.
/// </summary>
internal static class Hidden
{
    internal const string Version = "when-hidden";

    internal const string Title = "Hidden";

    internal const string Note = "This label compares the path kind with the literal audio. kind is article, so the when is false and the label is not rendered.";

    internal const string Dsl = """
        ForgeDsl
            .Label(ForgeDsl.Lit("Hidden"))
            .FontSize(22)
            .When(ForgeDsl.Eq(
                ForgeDsl.Path("kind"),
                ForgeDsl.Lit("audio")));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/when/hidden")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/hidden", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetWhenHidden");

    private static ComponentNode Body() => ExampleViews.Literal("Hidden").When(WhenView.Kind("audio"));
}
