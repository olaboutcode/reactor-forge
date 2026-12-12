using System.Text.Json.Nodes;
using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A MauiReactor content page that hosts <see cref="ForgeView"/> for the async document.
/// Data is a callback. The view stays on Loading until that callback returns the data document.
/// </summary>
internal sealed class AsyncExample : Component
{
    const string Address = ApiAddress.Origin + "/async";

    const string DataAddress = ApiAddress.Origin + "/async/data";

    static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(10) };

    string? _title;

    public override VisualNode Render()
    {
        var heading = string.IsNullOrEmpty(_title) ? "Async" : _title;
        var page = ContentPage(
                Grid(
                    "auto,*",
                    "*",
                    NavigationBar.BackNavigation(heading).GridRow(0),
                    Document().GridRow(1)))
            .HideNavigationBar();
        return string.IsNullOrEmpty(_title) ? page : page.Title(_title);
    }

    private ForgeView Document()
    {
        return new ForgeView()
            .Url(Address)
            .Data(Load)
            .OnTitle(Accept)
            .Loading(() => Waiting("Loading the data."))
            .Rendered(node => node)
            .Failed(message => Waiting(message));
    }

    // The pause keeps Loading on screen. The node is GET /async/data.
    private static async Task<JsonNode?> Load(CancellationToken cancellation)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(700), cancellation).ConfigureAwait(false);
        var body = await Client.GetStringAsync(DataAddress, cancellation).ConfigureAwait(false);
        return JsonNode.Parse(body);
    }

    private void Accept(string? title)
    {
        if (string.Equals(
            _title,
            title,
            StringComparison.Ordinal))
        {
            return;
        }

        _title = title;
        Invalidate();
    }

    private static MauiReactor.Label Waiting(string message)
    {
        return Label(message)
            .TextColor(Theme.IsDarkTheme ? Colors.White : Colors.Black)
            .FontSize(14)
            .Margin(24);
    }
}
