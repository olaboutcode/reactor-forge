using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Fetches a UI document and renders one screen.
/// It does not keep the document, the data, or the phase.
/// <see cref="Render"/> uses structure JSON the caller already has.
/// <see cref="Load"/> fetches that structure from a URL.
/// The data JSON comes from the caller.
/// A render returns <see cref="Rendered"/> or <see cref="Failed"/>.
/// <see cref="Loading"/> is only a caller's starting phase.
/// The app registers this service with its own <see cref="HttpClient"/>.
/// </summary>
public interface IForgeService
{
    /// <summary>
    /// Renders <paramref name="structure"/> against <paramref name="data"/>.
    /// <paramref name="screen"/> selects a screen.
    /// When it is omitted and the document has one screen, that screen is used.
    /// A url tap resolves against <paramref name="documentUrl"/> and calls <paramref name="openUrl"/> with the address and the row.
    /// <paramref name="back"/> handles a back tap for this render. When it is omitted, <see cref="Forge.Back"/> is used.
    /// </summary>
#pragma warning disable CA1716 // structure is the UI document.
    ForgePhase Render(
        string structure,
        JsonNode data,
        string? screen = null,
        string? documentUrl = null,
        System.Action<string, JsonNode?>? openUrl = null,
        System.Action<JsonNode?, ScreenState>? back = null);
#pragma warning restore CA1716

    /// <summary>
    /// Fetches the UI document at <paramref name="url"/> and renders it against <paramref name="data"/>.
    /// A cancelled <paramref name="cancellation"/> throws <see cref="OperationCanceledException"/>.
    /// A url tap resolves against <paramref name="url"/> and calls <paramref name="openUrl"/> with the address and the row.
    /// <paramref name="back"/> handles a back tap for this render. When it is omitted, <see cref="Forge.Back"/> is used.
    /// </summary>
    Task<ForgePhase> Load(
        string url,
        JsonNode? data = null,
        string? screen = null,
        System.Action<string, JsonNode?>? openUrl = null,
        System.Action<JsonNode?, ScreenState>? back = null,
        CancellationToken cancellation = default);
}
