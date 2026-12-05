using System.Text.Json.Nodes;
using ReactorForge;
using ReactorForge.DSL;

namespace Sample.Components;

sealed class HomePage : Component
{
    const string DocumentUrl = "http://localhost:5257/forge";

    const string DataJson = """
        {
          "prayers": [
            { "id": "p1", "title": "Morning Prayer", "author": { "city": "Kigali" } }
          ]
        }
        """;

    ForgeDocument? _document;

    JsonNode? _data;

    string? _error;

    protected override void OnMounted()
    {
        if (MauiControls.Application.Current is { } application)
        {
            application.UserAppTheme = AppTheme.Dark;
        }

        _ = Load();
    }

    public override VisualNode Render()
    {
        if (_error is not null)
        {
            return ContentPage("Reactor.Forge", [Label(_error).Margin(24)]);
        }

        if (_document is null || _data is null)
        {
            return ContentPage("Reactor.Forge", [Label("Loading the document.").Margin(24)]);
        }

        var page = Forge.Render(_document, "home", _data);
        if (page is null)
        {
            page = ContentPage("Reactor.Forge", [Label("The screen is empty.")]);
        }

        return page;
    }

    private async Task Load()
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var json = await client.GetStringAsync(DocumentUrl).ConfigureAwait(false);
            var document = Forge.Parse(json);
            var data = JsonNode.Parse(DataJson) ?? throw new InvalidOperationException("The data document is empty.");
            Dispatch(() =>
            {
                _document = document;
                _data = data;
                _error = null;
                Invalidate();
            });
        }
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException or FormatException or InvalidOperationException)
        {
            Dispatch(() =>
            {
                _error = error.Message;
                Invalidate();
            });
        }
    }

    private static void Dispatch(System.Action action)
    {
        var application = MauiControls.Application.Current;
        if (application?.Dispatcher.IsDispatchRequired == true)
        {
            application.Dispatcher.Dispatch(action);
            return;
        }

        action();
    }
}
