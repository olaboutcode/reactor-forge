using ReactorForge.DSL;

namespace Api.Forge.Commands;

/// <summary>
/// Popup names confirm. The host is told, and this build does not open it.
/// </summary>
internal static class Popup
{
    internal const string Version = "commands-popup";

    internal const string Title = "Popup";

    internal const string Note = "Popup names confirm. The host is told, and this build does not open it.";

    internal const string Dsl = """
        ForgeDsl
            .Button(ForgeDsl.Lit("Open confirm"))
            .On("tap", ForgeDsl.Popup("confirm"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/commands/popup")
            .OnIntent(intent =>
            {
                if (intent is ShowPopup popup)
                {
                    var name = popup.Name;
                }
            });
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/commands/popup", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetCommandsPopup");

    private static ComponentNode Body() => ExampleViews.Button("Open confirm").On("tap", ForgeDsl.Popup("confirm"));
}
