using ReactorForge.DSL;

namespace Server.Forge.When;

/// <summary>
/// This label compares the path kind with the literal article. kind is article, so the when is true.
/// </summary>
internal static class Shown
{
    internal const string Title = "Shown";

    internal const string Note = "This label compares the path kind with the literal article. kind is article, so the when is true.";

    internal const string Dsl = """
        ForgeDsl
            .Label(ForgeDsl.Lit("Shown"))
            .FontSize(22)
            .When(ForgeDsl.Eq(
                ForgeDsl.Path("kind"),
                ForgeDsl.Lit("article")));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/when/shown")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/shown", () => ExamplePage.Serve(Title, Note, Dsl, App, WhenData.Document, Body())).WithName("GetWhenShown");

    private static ComponentNode Body() => ExampleViews.Literal("Shown").When(WhenView.Kind("article"));
}
