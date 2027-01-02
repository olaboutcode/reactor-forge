using MauiReactor;
using ReactorForge.Document;
using ReactorForge.Motion.DSL;
using ReactorForge.Motion.DSL.Internals;

namespace ReactorForge.Motion;

/// <summary>
/// The motions attached to a parsed document, bound with Reactor.Motion.
/// </summary>
internal static class Playback
{
    internal static object? Push(ComponentNode node, int row)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentOutOfRangeException.ThrowIfNegative(row);

        var motions = node.Motions();
        var call = node.Player();
        return motions.Count == 0 && call is null
            ? null
            : new Held(motions.Count == 0 ? null : new Premiere(motions), call);
    }

    internal static object? Chain(object? own, object? pending) =>
        own is Held { Premiere: { } premiere } ? new Plans(premiere, pending as Plans) : pending;

    internal static VisualNode Bind(VisualNode visual, string? id, object? own, object? pending)
    {
        if (own is Held held)
        {
            if (held.Premiere is { } premiere)
            {
                visual = premiere.Bind(visual, id, self: true);
                premiere.RequireBound();
            }

            if (held.Call is { } call)
            {
                visual = Arm(visual, call);
            }
        }

        return pending is Plans plans ? plans.Bind(visual, id) : visual;
    }

    internal static void Seen(string? id, object? pending)
    {
        if (pending is Plans plans)
        {
            plans.Seen(id);
        }
    }

    private static VisualNode Arm(VisualNode visual, PlayerCall call)
    {
        if (visual is MauiReactor.Button button)
        {
            button.OnClicked(() => Players.Invoke(call));
            return visual;
        }

        if (visual is MauiReactor.IView view)
        {
            view.OnTapped(() => Players.Invoke(call));
        }

        return visual;
    }

    internal static ForgeDocument Attach(ForgeDocument document, string json)
    {
        MotionJson.Attach(document, json);
        return document;
    }
}
