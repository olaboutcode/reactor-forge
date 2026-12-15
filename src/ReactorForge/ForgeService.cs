using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Implements <see cref="IForgeService"/> with the <see cref="HttpClient"/> from <c>UseReactorForge</c>.
/// The service does not dispose that client.
/// It does not keep the document, the data, or the phase.
/// </summary>
public sealed class ForgeService : IForgeService
{
    private readonly HttpClient _client;

    /// <summary>
    /// Uses <paramref name="client"/> for <see cref="Load"/>. The caller owns that client.
    /// </summary>
    public ForgeService(HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        _client = client;
    }

    /// <summary>
    /// The client <see cref="Load"/> uses.
    /// </summary>
    internal HttpClient Client => _client;

    /// <inheritdoc />
    public ForgePhase Render(
        string structure,
        JsonNode data,
        string? page = null,
        string? documentUrl = null,
        System.Action<ForgeNavigation>? onNavigation = null,
        System.Action<ForgeIntent>? onIntent = null)
    {
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentNullException.ThrowIfNull(data);
        try
        {
            return View(structure, data, page, documentUrl, onNavigation, onIntent);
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
    public async Task<ForgePhase> Render(
        string structure,
        Func<CancellationToken, Task<JsonNode?>> data,
        string? page = null,
        string? documentUrl = null,
        System.Action<ForgeNavigation>? onNavigation = null,
        System.Action<ForgeIntent>? onIntent = null,
        CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentNullException.ThrowIfNull(data);
        try
        {
            var node = await data(cancellation).ConfigureAwait(false);
            cancellation.ThrowIfCancellationRequested();
            return Render(structure, node ?? new JsonObject(), page, documentUrl, onNavigation, onIntent);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception error)
        {
            return new Failed(error.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ForgePhase> Load(
        string url,
        JsonNode? data = null,
        string? page = null,
        System.Action<ForgeNavigation>? onNavigation = null,
        System.Action<ForgeIntent>? onIntent = null,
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
        return Render(structure, data ?? new JsonObject(), page, url, onNavigation, onIntent);
    }

    private static ForgePhase View(
        string structure,
        JsonNode data,
        string? page,
        string? documentUrl,
        System.Action<ForgeNavigation>? onNavigation,
        System.Action<ForgeIntent>? onIntent)
    {
        var document = Forge.Parse(structure);
        var name = Forge.PageName(document, page);
        var node = Forge.Render(document, name, data, documentUrl: documentUrl, onNavigation: onNavigation, onIntent: onIntent);
        return node is null
            ? new Failed("The page is empty.")
            : new Rendered(node) { Structure = structure, Title = document.Pages[name].Title };
    }
}
