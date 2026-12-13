using ReactorForge.DSL;

namespace Api.Forge.Commands;

/// <summary>
/// Back pops the page, and dismisses the modal when one is open.
/// </summary>
internal static class Back
{
    internal const string Version = "commands-back";

    internal const string Title = "Back";

    internal const string Note = "Back pops the page, and dismisses the modal when one is open.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/commands/back", () => ExamplePage.Serve(Version, Title, Note, Body())).WithName("GetCommandsBack");

    private static ComponentNode Body() => ExampleViews.Button("Back").On("tap", ForgeDsl.Back());
}
