using System.Text.Json.Nodes;

namespace ReactorForge.Internals;

/// <summary>
/// The row and the bag a reused visual reads when it is tapped.
/// The render that keeps the visual writes the current scope into this holder first.
/// </summary>
internal sealed class ScopeHold
{
    internal JsonNode? Node { get; set; }

    internal ScreenState? State { get; set; }
}
