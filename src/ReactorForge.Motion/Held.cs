using ReactorForge.Motion.DSL;

namespace ReactorForge.Motion;

/// <summary>
/// The recipes on this node, and the player call on its button.
/// </summary>
internal sealed class Held(Premiere? premiere, PlayerCall? call)
{
    internal Premiere? Premiere { get; } = premiere;

    internal PlayerCall? Call { get; } = call;
}
