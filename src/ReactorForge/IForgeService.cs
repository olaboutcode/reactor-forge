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
    /// </summary>
#pragma warning disable CA1716 // structure is the UI document.
    ForgePhase Render(string structure, JsonNode data, string? screen = null);
#pragma warning restore CA1716

    /// <summary>
    /// Fetches the UI document at <paramref name="url"/> and renders it against <paramref name="data"/>.
    /// A cancelled <paramref name="cancellation"/> throws <see cref="OperationCanceledException"/>.
    /// </summary>
    Task<ForgePhase> Load(string url, JsonNode? data = null, string? screen = null, CancellationToken cancellation = default);
}
