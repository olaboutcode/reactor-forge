using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Implements <see cref="IForgeService"/> with the <see cref="HttpClient"/> the app registered.
/// The service does not dispose that client.
/// It does not keep the document, the data, or the phase.
/// </summary>
public sealed class ForgeService : IForgeService
{
    private readonly HttpClient _client;

    /// <summary>Uses <paramref name="client"/> for <see cref="Load"/>. The caller owns that client.</summary>
    public ForgeService(HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        _client = client;
    }

    /// <inheritdoc />
    public ForgePhase Render(
        string structure,
        JsonNode data,
        string? screen = null,
        string? documentUrl = null,
        System.Action<string, JsonNode?>? openUrl = null,
        System.Action<JsonNode?, ScreenState>? back = null)
    {
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentNullException.ThrowIfNull(data);
        try
        {
            return View(structure, data, screen, documentUrl, openUrl, back);
        }
        catch (JsonException error)
        {
            return new Failed(error.Message);
        }
        catch (FormatException error)
        {
            return new Failed(error.Message);
        }
        catch (InvalidOperationException error)
        {
            return new Failed(error.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ForgePhase> Load(
        string url,
        JsonNode? data = null,
        string? screen = null,
        System.Action<string, JsonNode?>? openUrl = null,
        System.Action<JsonNode?, ScreenState>? back = null,
        CancellationToken cancellation = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        string structure;
        try
        {
            structure = await _client.GetStringAsync(url, cancellation).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            throw;
        }
        catch (HttpRequestException error)
        {
            return new Failed(error.Message);
        }
        catch (TaskCanceledException error)
        {
            return new Failed(error.Message);
        }

        cancellation.ThrowIfCancellationRequested();
        return Render(structure, data ?? new JsonObject(), screen, url, openUrl, back);
    }

    private static ForgePhase View(
        string structure,
        JsonNode data,
        string? screen,
        string? documentUrl,
        System.Action<string, JsonNode?>? openUrl,
        System.Action<JsonNode?, ScreenState>? back)
    {
        var document = Forge.Parse(structure);
        var name = ChooseScreen(document, screen);
        if (name is null)
        {
            return new Failed(ScreenFailure(document));
        }

        var node = Forge.Render(document, name, data, documentUrl: documentUrl, openUrl: openUrl, back: back);
        return node is null ? new Failed("The screen is empty.") : new Rendered(node) { Structure = structure };
    }

    private static string? ChooseScreen(ForgeDocument document, string? screen)
    {
        if (!string.IsNullOrWhiteSpace(screen))
        {
            return screen;
        }

        if (document.Screens.Count != 1)
        {
            return null;
        }

        foreach (var name in document.Screens.Keys)
        {
            return name;
        }

        return null;
    }

    private static string ScreenFailure(ForgeDocument document)
    {
        return document.Screens.Count == 0
            ? "The document has no screen."
            : "The document has more than one screen.";
    }
}
