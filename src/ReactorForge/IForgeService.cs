using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Fetches a UI document and returns one page.
/// It does not keep the data or the phase, and it does not build a visual. <see cref="ForgeView"/> renders the document. A host calls <c>Forge.Render</c> with it.
/// A <c>ConfigureCache</c> configuration keeps the structure JSON in the store the app supplies.
/// Render uses structure JSON the caller already has, or awaits a callback that returns the data.
/// Load fetches that structure from a URL. The caller keeps the data node for <c>Forge.Render</c>.
/// <see cref="ForgeCachePolicy.None"/> is the policy when the caller omits one and the builder sets none.
/// A call returns <see cref="ForgeLoaded"/> or <see cref="Failed"/>.
/// <c>ConfigureDocumentValidator</c> accepts the raw JSON after <c>Parse</c> and before the page is returned.
/// <see langword="false"/> is <see cref="Failed"/>. A missing hook leaves this service unchanged.
/// <see cref="Loading"/> is only a caller's starting phase. <see cref="Rendered"/> is the visual the view stores.
/// <c>UseReactorForge</c> registers one singleton. The client times out after 10 seconds.
/// <c>ConfigureClient</c> overrides that client, or sets its base address and default headers.
/// The service does not dispose the client or the store.
/// </summary>
public interface IForgeService
{
    /// <summary>
    /// Returns the page in <paramref name="structure"/>.
    /// <paramref name="page"/> selects a page.
    /// When it is omitted and the document has one page, that page is used.
    /// <paramref name="data"/> is not drawn. Pass it to <c>Forge.Render</c> with the returned document.
    /// Pass <paramref name="onNavigation"/> and <paramref name="onIntent"/> to that render. The service does not call them.
    /// A url is resolved against <paramref name="documentUrl"/> in that render.
    /// A missing handler throws <see cref="InvalidOperationException"/> when that action runs.
    /// </summary>
#pragma warning disable CA1716 // structure is the UI document.
    ForgePhase Render(
        string structure,
        JsonNode data,
        string? page = null,
        string? documentUrl = null,
        Action<ForgeNavigation>? onNavigation = null,
        Action<ForgeIntent>? onIntent = null);

    /// <summary>
    /// Awaits <paramref name="data"/>, then returns the page in <paramref name="structure"/>.
    /// The node is not drawn. Pass it to <c>Forge.Render</c> with the returned document. A null callback still returns the document.
    /// A cancelled <paramref name="cancellation"/> throws <see cref="OperationCanceledException"/>.
    /// Any other exception from the callback becomes <see cref="Failed"/>.
    /// <paramref name="page"/> selects a page.
    /// When it is omitted and the document has one page, that page is used.
    /// Pass <paramref name="onNavigation"/> and <paramref name="onIntent"/> to <c>Forge.Render</c>. The service does not call them.
    /// A url is resolved against <paramref name="documentUrl"/> in that render.
    /// A missing handler throws <see cref="InvalidOperationException"/> when that action runs.
    /// </summary>
    Task<ForgePhase> Render(
        string structure,
        Func<CancellationToken, Task<JsonNode?>> data,
        string? page = null,
        string? documentUrl = null,
        Action<ForgeNavigation>? onNavigation = null,
        Action<ForgeIntent>? onIntent = null,
        CancellationToken cancellation = default);
#pragma warning restore CA1716

    /// <summary>
    /// Fetches the UI document at <paramref name="url"/> and returns that page.
    /// <paramref name="data"/> is not drawn. Pass it to <c>Forge.Render</c> with the returned document.
    /// <paramref name="cache"/> selects the policy. A null policy uses the one from <c>ConfigureCache</c> on <c>UseReactorForge</c>.
    /// <see cref="ForgeCachePolicy.None"/> fetches and leaves the store unread.
    /// <see cref="ForgeCachePolicy.NetworkFirst(System.TimeSpan?)"/> writes a body that parses, and a failed request returns a fresh stored body.
    /// <see cref="ForgeCachePolicy.CacheFirst(System.TimeSpan?)"/> fetches, and a failed request returns the stored body, including an expired one.
    /// <see cref="ForgeCachePolicy.CacheOnly()"/> returns the stored body and sends no request. A missing body fails.
    /// A cancelled <paramref name="cancellation"/> throws <see cref="OperationCanceledException"/>.
    /// Pass <paramref name="onNavigation"/> and <paramref name="onIntent"/> to <c>Forge.Render</c>. The service does not call them.
    /// A url is resolved against <paramref name="url"/> in that render.
    /// A missing handler throws <see cref="InvalidOperationException"/> when that action runs.
    /// </summary>
    Task<ForgePhase> Load(
        string url,
        JsonNode? data = null,
        string? page = null,
        Action<ForgeNavigation>? onNavigation = null,
        Action<ForgeIntent>? onIntent = null,
        ForgeCachePolicy? cache = null,
        CancellationToken cancellation = default);
}
