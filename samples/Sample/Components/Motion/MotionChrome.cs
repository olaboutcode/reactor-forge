using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components.Motion;

/// <summary>
/// The shell around one motion document. The document defines the player and the buttons.
/// </summary>
internal static class MotionChrome
{
    internal static VisualNode Page(string title, string path, JsonNode? data = null)
    {
        return Component.ContentPage(
                Component.Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(title).GridRow(0),
                    Component.ScrollView(View(path, data))
                        .VerticalScrollBarVisibility(ScrollBarVisibility.Never)
                        .VFill()
                        .GridRow(1)))
            .HideNavigationBar();
    }

    private static ForgeView View(string path, JsonNode? data)
    {
        var view = new ForgeView()
            .Url(ApiAddress.Origin + path)
            .Loading(() => Waiting("Loading the document."))
            .Failed(message => Waiting(message));
        return data is null ? view : view.Data(data);
    }

    private static MauiReactor.Label Waiting(string message) =>
        new MauiReactor.Label(message)
            .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black)
            .FontSize(14)
            .Margin(24);
}
