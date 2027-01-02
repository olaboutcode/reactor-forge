using MauiReactor;

namespace ReactorForge.Motion;

/// <summary>
/// One node's motions, then the motions of the nodes that contain it.
/// </summary>
internal sealed class Plans(Premiere premiere, Plans? next)
{
    internal VisualNode Bind(VisualNode visual, string? id)
    {
        visual = premiere.Bind(visual, id, self: false);
        return next is null ? visual : next.Bind(visual, id);
    }

    internal void Seen(string? id)
    {
        premiere.Seen(id);
        next?.Seen(id);
    }
}
