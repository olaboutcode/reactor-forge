using MauiReactor;
using ReactorForge.DSL;
using ReactorForge.Motion.DSL;
using ReactorForge.Motion.DSL.Internals;

namespace ReactorForge.Motion;

/// <summary>The motions attached to a parsed document, played with Reactor.Motion.</summary>
internal static class Playback
{
    internal static object? Push(ComponentNode node, int row)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentOutOfRangeException.ThrowIfNegative(row);

        var motions = node.Motions();
        return motions.Count == 0 ? null : new Premiere(motions);
    }

    internal static object? Chain(object? own, object? pending) =>
        own is Premiere premiere ? new Plans(premiere, pending as Plans) : pending;

    internal static VisualNode Bind(VisualNode visual, string? id, object? own, object? pending)
    {
        if (own is Premiere premiere)
        {
            visual = premiere.Bind(visual, id, self: true);
            premiere.RequireBound();
        }

        return pending is Plans plans ? plans.Bind(visual, id) : visual;
    }

    internal static ForgeDocument Attach(ForgeDocument document, string json)
    {
        MotionJson.Attach(document, json);
        return document;
    }
}
