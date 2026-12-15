using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Fetches a UI document and renders one page.
/// It does not keep the document, the data, or the phase.
/// Render uses structure JSON the caller already has, or awaits a callback that returns the data.
/// Load fetches that structure from a URL and takes the node the caller already has.
/// A render returns <see cref="Rendered"/> or <see cref="Failed"/>.
/// <see cref="Loading"/> is only a caller's starting phase.
/// <c>UseReactorForge</c> registers one singleton. The client times out after 10 seconds.
/// <c>ConfigureClient</c> overrides that client, or sets its base address and default headers.
/// The service does not dispose the client.
/// </summary>
public interface IForgeService
{
    /// <summary>
    /// Renders <paramref name="structure"/> against <paramref name="data"/>.
    /// <paramref name="page"/> selects a page.
    /// When it is omitted and the document has one page, that page is used.
    /// A navigation calls <paramref name="onNavigation"/>. A url is resolved against <paramref name="documentUrl"/> first.
    /// A popup calls <paramref name="onIntent"/>. The view does not open the popup.
    /// A missing handler throws <see cref="InvalidOperationException"/> when that action runs.
    /// </summary>
#pragma warning disable CA1716 // structure is the UI document.
    ForgePhase Render(
        string structure,
        JsonNode data,
        string? page = null,
        string? documentUrl = null,
        System.Action<ForgeNavigation>? onNavigation = null,
        System.Action<ForgeIntent>? onIntent = null);

    /// <summary>
    /// Awaits <paramref name="data"/>, then renders <paramref name="structure"/> against that node.
    /// A null node renders against an empty object.
    /// A cancelled <paramref name="cancellation"/> throws <see cref="OperationCanceledException"/>.
    /// Any other exception from the callback becomes <see cref="Failed"/>.
    /// <paramref name="page"/> selects a page.
    /// When it is omitted and the document has one page, that page is used.
    /// A navigation calls <paramref name="onNavigation"/>. A url is resolved against <paramref name="documentUrl"/> first.
    /// A popup calls <paramref name="onIntent"/>. The view does not open the popup.
    /// A missing handler throws <see cref="InvalidOperationException"/> when that action runs.
    /// </summary>
    Task<ForgePhase> Render(
        string structure,
        Func<CancellationToken, Task<JsonNode?>> data,
        string? page = null,
        string? documentUrl = null,
        System.Action<ForgeNavigation>? onNavigation = null,
        System.Action<ForgeIntent>? onIntent = null,
        CancellationToken cancellation = default);
#pragma warning restore CA1716

    /// <summary>
    /// Fetches the UI document at <paramref name="url"/> and renders it against <paramref name="data"/>.
    /// A cancelled <paramref name="cancellation"/> throws <see cref="OperationCanceledException"/>.
    /// A navigation calls <paramref name="onNavigation"/>. A url is resolved against <paramref name="url"/> first.
    /// A popup calls <paramref name="onIntent"/>. The view does not open the popup.
    /// A missing handler throws <see cref="InvalidOperationException"/> when that action runs.
    /// </summary>
    Task<ForgePhase> Load(
        string url,
        JsonNode? data = null,
        string? page = null,
        System.Action<ForgeNavigation>? onNavigation = null,
        System.Action<ForgeIntent>? onIntent = null,
        CancellationToken cancellation = default);
}
