using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// The phase a <see cref="ForgeView"/> is showing.
/// The loaded structure stays here so a new data value can render again.
/// The screen state stays here so a later render uses the same bag.
/// </summary>
public sealed class ForgeViewState
{
    /// <summary>
    /// The current phase. A new view starts at <see cref="Loading"/>.
    /// </summary>
    public ForgePhase Phase { get; set; } = new Loading();

    internal string? Structure { get; set; }

    internal ForgeDocument? Document { get; set; }

    internal ScreenState? Bag { get; set; }

    internal string? BagPage { get; set; }

    internal Internals.PlaceTable? Places { get; set; }

    internal string? PlacePage { get; set; }

    internal string? Url { get; set; }

    internal JsonNode? Data { get; set; }

    internal string? Page { get; set; }

    internal CancellationTokenSource? Load { get; set; }

    internal Task? Work { get; set; }

    internal ForgeRenderReason PendingReason { get; set; }

    internal HashSet<string> LiteralKeys { get; } = [with(StringComparer.Ordinal)];

    internal int Epoch { get; set; }

    // Drawn starts behind Epoch so the first render runs.
    internal int Drawn { get; set; } = -1;
}
