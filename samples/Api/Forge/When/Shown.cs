using ReactorForge.DSL;

namespace Api.Forge.When;

/// <summary>
/// This label compares the path kind with the literal article. kind is article, so the when is true.
/// </summary>
internal static class Shown
{
    internal const string Version = "when-shown";

    internal const string Title = "Shown";

    internal const string Note = "This label compares the path kind with the literal article. kind is article, so the when is true.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/shown", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetWhenShown");

    private static ComponentNode Body() => ExampleViews.Literal("Shown").When(WhenView.Kind("article"));
}
