using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Lets Reactor.Forge.Motion bind a node's motions while <c>Forge.Render</c> still returns the visual.
/// The delegates stay unset until that package loads. Reactor.Forge does not play a motion itself.
/// </summary>
internal static class MotionHook
{
    /// <summary>
    /// Reads the motions on a parsed document. The document is the one <c>Parse</c> will cache.
    /// </summary>
    internal static Func<ForgeDocument, string, ForgeDocument>? Attach { get; set; }

    /// <summary>
    /// Builds the motions for one node and one repeated row. Null when the node has none.
    /// </summary>
    internal static Func<ComponentNode, int, object?>? Push { get; set; }

    /// <summary>
    /// Puts this node's motions in front of the motions inherited from its ancestors.
    /// </summary>
    internal static Func<object?, object?, object?>? Chain { get; set; }

    /// <summary>
    /// Binds this node's motions, then the ancestor motions whose target is this node's id.
    /// </summary>
    internal static Func<VisualNode, string?, object?, object?, VisualNode>? Bind { get; set; }

    /// <summary>
    /// Marks an ancestor motion whose target is this id as present. It does not bind.
    /// </summary>
    internal static Action<string?, object?>? Seen { get; set; }
}
