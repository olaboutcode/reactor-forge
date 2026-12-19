using System.Text.Json.Nodes;

namespace ClientApp.Components.Async;

/// <summary>
/// Data is a callback. The view stays on Loading until that callback returns the data document.
/// </summary>
internal sealed class CallbackExample : Component
{
    const string DataAddress = ApiAddress.Origin + "/async/data";

    static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(10) };

    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Async")
            .Path("/async")
            .Loading("Loading the data.")
            .Load(Load);
    }

    // The pause keeps Loading on screen. The node is GET /async/data.
    private static async Task<JsonNode?> Load(CancellationToken cancellation)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(700), cancellation).ConfigureAwait(false);
        var body = await Client.GetStringAsync(DataAddress, cancellation).ConfigureAwait(false);
        return JsonNode.Parse(body);
    }
}
