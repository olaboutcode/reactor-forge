using ReactorForge.DSL;

namespace Api.Forge.When;

/// <summary>
/// This stack compares the path kind with the literal audio. kind is article, so the stack is hidden. The child has no when, and it is hidden with the stack.
/// </summary>
internal static class HiddenStack
{
    internal const string Version = "when-hidden-stack";

    internal const string Title = "Hidden stack";

    internal const string Note = "This stack compares the path kind with the literal audio. kind is article, so the stack is hidden. The child has no when, and it is hidden with the stack.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Child of a hidden stack"))
                    .FontSize(22))
            .When(ForgeDsl.Eq(
                ForgeDsl.Path("kind"),
                ForgeDsl.Lit("audio")));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/when/hidden-stack")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/hidden-stack", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetWhenHiddenStack");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .VStack(ExampleViews.Literal("Child of a hidden stack"))
            .When(WhenView.Kind("audio"));
    }
}
