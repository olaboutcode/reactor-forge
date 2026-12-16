using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Implements <see cref="IForgeService"/> with the <see cref="HttpClient"/> from <c>UseReactorForge</c>.
/// The service does not dispose that client or the store.
/// It does not keep the data or the phase. A configured store keeps the structure JSON.
/// </summary>
public sealed class ForgeService : IForgeService
{
    private readonly HttpClient _client;

    private readonly IForgeCacheStore? _store;

    private readonly ForgeCachePolicy _policy;

    private readonly string _scope;

    private readonly TimeProvider _clock;

    /// <summary>
    /// Uses <paramref name="client"/> for <see cref="Load"/>. The caller owns that client.
    /// This service has no store, so a load only fetches.
    /// </summary>
    public ForgeService(HttpClient client)
        : this(client, null, ForgeCachePolicy.None, string.Empty, TimeProvider.System)
    {
    }

    /// <summary>
    /// Uses <paramref name="client"/>, <paramref name="store"/>, and <paramref name="policy"/> for <see cref="Load"/>.
    /// The caller owns the client and the store.
    /// </summary>
    internal ForgeService(
        HttpClient client,
        IForgeCacheStore? store,
        ForgeCachePolicy policy,
        string scope,
        TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(clock);
        _client = client;
        _store = store;
        _policy = policy;
        _scope = scope;
        _clock = clock;
    }

    /// <summary>
    /// The client <see cref="Load"/> uses.
    /// </summary>
    internal HttpClient Client => _client;

    /// <summary>
    /// The store <see cref="Load"/> uses, or null when the service only fetches.
    /// </summary>
    internal IForgeCacheStore? Store => _store;

    /// <summary>
    /// The policy a load uses when the caller omits one.
    /// </summary>
    internal ForgeCachePolicy Policy => _policy;

    /// <summary>
    /// The label stored with each URL.
    /// </summary>
    internal string Scope => _scope;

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
        ForgeCachePolicy? cache = null,
        CancellationToken cancellation = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        var policy = cache ?? _policy;
        cancellation.ThrowIfCancellationRequested();
        var node = data ?? new JsonObject();
        if (policy.Kind == ForgeCachePolicy.CacheKind.CacheOnly)
        {
            return await ReadStored(url, node, page, onNavigation, onIntent, cancellation).ConfigureAwait(false);
        }

        if (_store is null || policy.Kind == ForgeCachePolicy.CacheKind.None)
        {
            return await Fetch(url, node, page, onNavigation, onIntent, cancellation).ConfigureAwait(false);
        }

        var stored = await ReadValid(url, cancellation).ConfigureAwait(false);
        string body;
        try
        {
            body = await _client.GetStringAsync(url, cancellation).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            throw;
        }
        catch (HttpRequestException error)
        {
            return Recover(stored, policy, error.Message, node, page, url, onNavigation, onIntent);
        }
        catch (TaskCanceledException error)
        {
            return Recover(stored, policy, error.Message, node, page, url, onNavigation, onIntent);
        }

        cancellation.ThrowIfCancellationRequested();
        if (!Parses(body))
        {
            var failed = Render(body, node, page, url, onNavigation, onIntent);
            var message = failed is Failed error ? error.Message : "The document could not be parsed.";
            return Recover(stored, policy, message, node, page, url, onNavigation, onIntent);
        }

        var rendered = Render(body, node, page, url, onNavigation, onIntent);
        if (rendered is Rendered)
        {
            await _store.WriteAsync(_scope, url, body, _clock.GetUtcNow(), cancellation).ConfigureAwait(false);
        }

        return rendered;
    }

    /// <summary>
    /// Returns a fresh stored structure when the effective policy is cache-first.
    /// A miss, an expired body, and any other policy return null. This call does not fetch.
    /// </summary>
    internal async Task<string?> ReadCache(string url, ForgeCachePolicy? cache, CancellationToken cancellation)
    {
        var policy = cache ?? _policy;
        if (_store is null || policy.Kind != ForgeCachePolicy.CacheKind.CacheFirst)
        {
            return null;
        }

        var stored = await ReadValid(url, cancellation).ConfigureAwait(false);
        return stored is null || !Fresh(stored, policy.MaxAge) ? null : stored.Json;
    }

    private async Task<ForgePhase> ReadStored(
        string url,
        JsonNode data,
        string? page,
        System.Action<ForgeNavigation>? onNavigation,
        System.Action<ForgeIntent>? onIntent,
        CancellationToken cancellation)
    {
        if (_store is null)
        {
            return new Failed("A stored document is missing.");
        }

        var stored = await ReadValid(url, cancellation).ConfigureAwait(false);
        return stored is null
            ? new Failed("A stored document is missing.")
            : Render(stored.Json, data, page, url, onNavigation, onIntent);
    }

    private async Task<ForgeCacheRecord?> ReadValid(string url, CancellationToken cancellation)
    {
        var stored = await _store!.ReadAsync(_scope, url, cancellation).ConfigureAwait(false);
        if (stored is null)
        {
            return null;
        }

        if (Parses(stored.Json))
        {
            return stored;
        }

        await _store.RemoveAsync(_scope, url, cancellation).ConfigureAwait(false);
        return null;
    }

    private ForgePhase Recover(
        ForgeCacheRecord? stored,
        ForgeCachePolicy policy,
        string message,
        JsonNode data,
        string? page,
        string url,
        System.Action<ForgeNavigation>? onNavigation,
        System.Action<ForgeIntent>? onIntent)
    {
        var stale = stored is not null && !Fresh(stored, policy.MaxAge);
        return stored is null || (stale && policy.Kind != ForgeCachePolicy.CacheKind.CacheFirst)
            ? new Failed(message)
            : Render(stored.Json, data, page, url, onNavigation, onIntent);
    }

    private bool Fresh(ForgeCacheRecord stored, TimeSpan? maxAge) =>
        maxAge is null || _clock.GetUtcNow() - stored.StoredAt < maxAge.Value;

    private async Task<ForgePhase> Fetch(
        string url,
        JsonNode data,
        string? page,
        System.Action<ForgeNavigation>? onNavigation,
        System.Action<ForgeIntent>? onIntent,
        CancellationToken cancellation)
    {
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
        return Render(structure, data, page, url, onNavigation, onIntent);
    }

    private static bool Parses(string json)
    {
        try
        {
            Forge.Parse(json);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
        catch (FormatException)
        {
            return false;
        }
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
