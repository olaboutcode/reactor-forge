using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// The phase a <see cref="ForgeView"/> is showing.
/// The loaded structure stays here so a new data value can render again.
/// </summary>
public sealed class ForgeViewState
{
    /// <summary>The current phase. A new view starts at <see cref="Loading"/>.</summary>
    public ForgePhase Phase { get; set; } = new Loading();

    internal string? Structure { get; set; }

    internal string? Url { get; set; }

    internal JsonNode? Data { get; set; }

    internal string? Screen { get; set; }

    internal CancellationTokenSource? Load { get; set; }

    internal Task? Work { get; set; }
}
