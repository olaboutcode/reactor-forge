using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.Motion;

/// <summary>
/// The shell around one motion document. The document defines the player and the buttons.
/// </summary>
internal static class MotionChrome
{
    internal static VisualNode Page(string title, string path, JsonNode? data = null, string? notice = null)
    {
        var document = View(path, data);
        return string.IsNullOrEmpty(notice)
            ? Component.ContentPage(
                    Component.Grid(
                        "auto,*",
                        "*",
                        NavigationBar.BackNavigation(title).GridRow(0),
                        Component.ScrollView(document)
                            .VerticalScrollBarVisibility(ScrollBarVisibility.Never)
                            .VFill()
                            .GridRow(1)))
                .HideNavigationBar()
            : Component.ContentPage(
                    Component.Grid(
                        "auto,auto,*",
                        "*",
                        NavigationBar.BackNavigation(title).GridRow(0),
                        Status(notice).GridRow(1),
                        Component.ScrollView(document)
                            .VerticalScrollBarVisibility(ScrollBarVisibility.Never)
                            .VFill()
                            .GridRow(2)))
                .HideNavigationBar();
    }

    private static MauiReactor.Label Status(string notice)
    {
        return new MauiReactor.Label(notice)
            .FontSize(16)
            .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black)
            .Margin(24, 24, 24, 0);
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
