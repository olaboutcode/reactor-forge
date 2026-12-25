using System.Text.Json;
using System.Text.Json.Nodes;
using ReactorForge.Internals;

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

    private readonly Func<string, ForgeDocument, CancellationToken, ValueTask<bool>>? _validate;

    /// <summary>
    /// Uses <paramref name="client"/> for <see cref="Load"/>. The caller owns that client.
    /// This service has no store, so a load only fetches.
    /// </summary>
    public ForgeService(HttpClient client)
        : this(client, null, ForgeCachePolicy.None, string.Empty, TimeProvider.System, null)
    {
    }

    /// <summary>
    /// Uses <paramref name="client"/> for <see cref="Load"/> and <paramref name="validate"/> before a page is drawn.
    /// The caller owns that client. This service has no store, so a load only fetches.
    /// </summary>
    internal ForgeService(HttpClient client, Func<string, ForgeDocument, CancellationToken, ValueTask<bool>>? validate)
        : this(client, store: null, ForgeCachePolicy.None, string.Empty, TimeProvider.System, validate)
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
        TimeProvider clock,
        Func<string, ForgeDocument, CancellationToken, ValueTask<bool>>? validate = null)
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
        _validate = validate;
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
        Action<ForgeNavigation>? onNavigation = null,
        Action<ForgeIntent>? onIntent = null)
    {
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentNullException.ThrowIfNull(data);
        try
        {
            return Complete(DrawAsync(
                structure,
                data,
                page,
                documentUrl,
                onNavigation,
                onIntent,
                CancellationToken.None));
        }
        catch (JsonException error)
        {
            return FailedPhase(error.Message, error);
        }
        catch (FormatException error)
        {
            return FailedPhase(error.Message, error);
        }
        catch (InvalidOperationException error)
        {
            return FailedPhase(error.Message, error);
        }
    }

    /// <inheritdoc />
    public async Task<ForgePhase> Render(
        string structure,
        Func<CancellationToken, Task<JsonNode?>> data,
        string? page = null,
        string? documentUrl = null,
        Action<ForgeNavigation>? onNavigation = null,
        Action<ForgeIntent>? onIntent = null,
        CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(structure);
        ArgumentNullException.ThrowIfNull(data);
        JsonNode node;
        try
        {
            var loaded = await data(cancellation).ConfigureAwait(false);
            cancellation.ThrowIfCancellationRequested();
            node = loaded ?? new JsonObject();
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception error)
        {
            return FailedPhase(error.Message, error);
        }

        try
        {
            return await DrawAsync(
                structure,
                node,
                page,
                documentUrl,
                onNavigation,
                onIntent,
                cancellation
            ).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception error)
        {
            return FailedPhase(error.Message, error);
        }
    }

    /// <inheritdoc />
    public async Task<ForgePhase> Load(
        string url,
        JsonNode? data = null,
        string? page = null,
        Action<ForgeNavigation>? onNavigation = null,
        Action<ForgeIntent>? onIntent = null,
        ForgeCachePolicy? cache = null,
        CancellationToken cancellation = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        var policy = cache ?? _policy;
        cancellation.ThrowIfCancellationRequested();
        var node = data ?? new JsonObject();
        return policy.Kind == ForgeCachePolicy.CacheKind.CacheOnly
            ? await ReadStored(url, node, page, onNavigation, onIntent, cancellation).ConfigureAwait(false)
            : _store is null || policy.Kind == ForgeCachePolicy.CacheKind.None
                ? await Fetch(url, node, page, onNavigation, onIntent, cancellation).ConfigureAwait(false)
                : await FetchAndStore(url, node, page, onNavigation, onIntent, policy, cancellation).ConfigureAwait(false);
    }

    private async Task<ForgePhase> FetchAndStore(
        string url,
        JsonNode node,
        string? page,
        Action<ForgeNavigation>? onNavigation,
        Action<ForgeIntent>? onIntent,
        ForgeCachePolicy policy,
        CancellationToken cancellation)
    {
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
            return await Recover(stored, policy, error, node, page, url, onNavigation, onIntent, cancellation)
                .ConfigureAwait(false);
        }
        catch (TaskCanceledException error)
        {
            return await Recover(stored, policy, error, node, page, url, onNavigation, onIntent, cancellation)
                .ConfigureAwait(false);
        }

        cancellation.ThrowIfCancellationRequested();
        if (!TryOpen(body, url, out var parseError))
        {
            return await Recover(
                stored,
                policy,
                parseError ?? new FormatException("The document could not be parsed."),
                node,
                page,
                url,
                onNavigation,
                onIntent,
                cancellation).ConfigureAwait(false);
        }

        var rendered = await Serve(body, node, page, url, onNavigation, onIntent, cancellation).ConfigureAwait(false);
        if (rendered is Rendered)
        {
            await _store!.WriteAsync(_scope, url, body, _clock.GetUtcNow(), cancellation).ConfigureAwait(false);
        }

        return rendered;
    }

    /// <summary>
    /// Returns a fresh stored structure when the effective policy is cache-first.
    /// A miss, an expired body, a body the validator rejects, and any other policy return null. This call does not fetch.
    /// </summary>
    internal async Task<string?> ReadCache(string url, ForgeCachePolicy? cache, CancellationToken cancellation)
    {
        var policy = cache ?? _policy;
        if (_store is null || policy.Kind != ForgeCachePolicy.CacheKind.CacheFirst)
        {
            return null;
        }

        var stored = await ReadValid(url, cancellation).ConfigureAwait(false);
        if (stored is null || !Fresh(stored, policy.MaxAge))
        {
            return null;
        }

        var rejected = await Gate(stored.Json, Open(stored.Json, url), cancellation).ConfigureAwait(false);
        return rejected is null ? stored.Json : null;
    }

    private async Task<ForgePhase> ReadStored(
        string url,
        JsonNode data,
        string? page,
        Action<ForgeNavigation>? onNavigation,
        Action<ForgeIntent>? onIntent,
        CancellationToken cancellation)
    {
        if (_store is null)
        {
            return FailedPhase("A stored document is missing.");
        }

        var stored = await ReadValid(url, cancellation).ConfigureAwait(false);
        return stored is null
            ? FailedPhase("A stored document is missing.")
            : await Serve(stored.Json, data, page, url, onNavigation, onIntent, cancellation).ConfigureAwait(false);
    }

    private async Task<ForgeCacheRecord?> ReadValid(string url, CancellationToken cancellation)
    {
        var stored = await _store!.ReadAsync(_scope, url, cancellation).ConfigureAwait(false);
        if (stored is null)
        {
            return null;
        }

        if (TryOpen(stored.Json, url, out var error))
        {
            return stored;
        }

        var message = error?.Message ?? "The document could not be parsed.";
        DebugHook.Report(ForgeDebugKind.RenderFailed, message: message, error: error);
        await _store.RemoveAsync(_scope, url, cancellation).ConfigureAwait(false);
        return null;
    }

    private async Task<ForgePhase> Recover(
        ForgeCacheRecord? stored,
        ForgeCachePolicy policy,
        Exception error,
        JsonNode data,
        string? page,
        string url,
        Action<ForgeNavigation>? onNavigation,
        Action<ForgeIntent>? onIntent,
        CancellationToken cancellation)
    {
        var stale = stored is not null && !Fresh(stored, policy.MaxAge);
        if (stored is null || (stale && policy.Kind != ForgeCachePolicy.CacheKind.CacheFirst))
        {
            return FailedPhase(error.Message, error);
        }

        DebugHook.Report(ForgeDebugKind.RenderFailed, message: error.Message, error: error);
        return await Serve(stored.Json, data, page, url, onNavigation, onIntent, cancellation).ConfigureAwait(false);
    }

    private bool Fresh(ForgeCacheRecord stored, TimeSpan? maxAge) =>
        maxAge is null || _clock.GetUtcNow() - stored.StoredAt < maxAge.Value;

    private async Task<ForgePhase> Fetch(
        string url,
        JsonNode data,
        string? page,
        Action<ForgeNavigation>? onNavigation,
        Action<ForgeIntent>? onIntent,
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
            return FailedPhase(error.Message, error);
        }
        catch (TaskCanceledException error)
        {
            return FailedPhase(error.Message, error);
        }

        cancellation.ThrowIfCancellationRequested();
        return await Serve(structure, data, page, url, onNavigation, onIntent, cancellation).ConfigureAwait(false);
    }

    private bool TryOpen(string json, string? url, out Exception? error)
    {
        try
        {
            Open(json, url);
            error = null;
            return true;
        }
        catch (JsonException exception)
        {
            error = exception;
            return false;
        }
        catch (FormatException exception)
        {
            error = exception;
            return false;
        }
    }

    private ForgeDocument Open(string json, string? url)
    {
        if (Forge.Find(json) is { } cached)
        {
            return cached;
        }

        if (url is not null && ReadLowered(url, json) is { } restored)
        {
            Forge.Remember(restored);
            return restored;
        }

        return Forge.Parse(json);
    }

    private ForgeDocument? ReadLowered(string url, string json) =>
        _store is ForgeFileCacheStore files ? files.TryReadLowered(_scope, url, json) : null;

    private void WriteLowered(string? url, ForgeDocument document)
    {
        if (url is not null && _store is ForgeFileCacheStore files)
        {
            files.TryWriteLowered(_scope, url, document);
        }
    }

    private static ForgePhase FailedPhase(string message, Exception? error = null)
    {
        DebugHook.Report(ForgeDebugKind.RenderFailed, message: message, error: error);
        return new Failed(message);
    }

    private async ValueTask<ForgePhase?> Gate(string json, ForgeDocument document, CancellationToken cancellation)
    {
        var validate = _validate;
        if (validate is null)
        {
            return null;
        }

        try
        {
            var accepted = await validate(json, document, cancellation).ConfigureAwait(false);
            return accepted ? null : (ForgePhase?)FailedPhase("The document was rejected.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception error)
        {
            return FailedPhase(error.Message, error);
        }
    }

    private async ValueTask<ForgePhase> DrawAsync(
        string structure,
        JsonNode data,
        string? page,
        string? documentUrl,
        Action<ForgeNavigation>? onNavigation,
        Action<ForgeIntent>? onIntent,
        CancellationToken cancellation)
    {
        var document = Open(structure, documentUrl);
        var rejected = await Gate(structure, document, cancellation).ConfigureAwait(false);
        if (rejected is { } failed)
        {
            return failed;
        }

        var phase = View(structure, data, page, documentUrl, onNavigation, onIntent, document);
        if (phase is Rendered)
        {
            WriteLowered(documentUrl, document);
        }

        return phase;
    }

    private async Task<ForgePhase> Serve(
        string structure,
        JsonNode data,
        string? page,
        string? documentUrl,
        Action<ForgeNavigation>? onNavigation,
        Action<ForgeIntent>? onIntent,
        CancellationToken cancellation)
    {
        try
        {
            return await DrawAsync(structure, data, page, documentUrl, onNavigation, onIntent, cancellation)
                .ConfigureAwait(false);
        }
        catch (JsonException error)
        {
            return FailedPhase(error.Message, error);
        }
        catch (FormatException error)
        {
            return FailedPhase(error.Message, error);
        }
        catch (InvalidOperationException error)
        {
            return FailedPhase(error.Message, error);
        }
    }

    private static ForgePhase Complete(ValueTask<ForgePhase> draw) =>
        draw.IsCompletedSuccessfully ? draw.Result : draw.AsTask().GetAwaiter().GetResult();

    private static ForgePhase View(
        string structure,
        JsonNode data,
        string? page,
        string? documentUrl,
        Action<ForgeNavigation>? onNavigation,
        Action<ForgeIntent>? onIntent,
        ForgeDocument document)
    {
        var name = Forge.PageName(document, page);
        var node = Forge.Render(document, name, data, documentUrl: documentUrl, onNavigation: onNavigation, onIntent: onIntent);
        return node is null
            ? FailedPhase("The page is empty.")
            : new Rendered(node) { Structure = structure, Title = document.Pages[name].Title, Document = document };
    }
}
