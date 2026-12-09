using System.Collections;
using System.Reflection;
using Reactor.Motion;

namespace Sample.Components;

/// <summary>
/// Connects each recipe's Play and Reset buttons to the player bound on that recipe.
/// Play runs from the start. Reset returns the view to the start pose.
/// </summary>
static class MotionControls
{
    internal static void Wire(VisualNode node)
    {
        var children = Nodes(node);
        foreach (var child in children)
        {
            var play = Cue(child, "Play");
            var reset = Cue(child, "Reset");
            if (play is null || reset is null)
            {
                continue;
            }

            var motion = MotionOf(children, child);
            if (motion is null)
            {
                continue;
            }

            var captured = motion;
            play.OnClicked(() => Replay(captured));
            reset.OnClicked(() => ResetPose(captured));
        }

        foreach (var child in children)
        {
            Wire(child);
        }
    }

    private static void Replay(VisualNode motion)
    {
        if (Player(motion) is not { } player)
        {
            return;
        }

        player.Reset();
        player.Forward();
    }

    private static void ResetPose(VisualNode motion) => Player(motion)?.Reset();

    private static MotionPlayer? Player(VisualNode motion)
    {
        var field = motion.GetType().GetField("_player", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(motion) as MotionPlayer;
    }

    private static VisualNode? MotionOf(VisualNode[] siblings, VisualNode buttons)
    {
        VisualNode? found = null;
        foreach (var sibling in siblings)
        {
            if (ReferenceEquals(sibling, buttons))
            {
                continue;
            }

            foreach (var motion in Motions(sibling))
            {
                if (found is not null)
                {
                    return null;
                }

                found = motion;
            }
        }

        return found;
    }

    private static IEnumerable<VisualNode> Motions(VisualNode node)
    {
        if (string.Equals(node.GetType().Name, "MotionElement", StringComparison.Ordinal))
        {
            yield return node;
            yield break;
        }

        foreach (var child in Nodes(node))
        {
            foreach (var motion in Motions(child))
            {
                yield return motion;
            }
        }
    }

    private static MauiReactor.Button? Cue(VisualNode node, string title)
    {
        foreach (var child in Nodes(node))
        {
            if (child is MauiReactor.Button button && string.Equals(Caption(button), title, StringComparison.Ordinal))
            {
                return button;
            }
        }

        return null;
    }

    private static string Caption(VisualNode node)
    {
        var property = node.GetType().GetProperty("Text", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (property?.GetValue(node) is string text && text.Length > 0)
        {
            return text;
        }

        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) is IDictionary bag && bag.Contains(MauiControls.Button.TextProperty)
            ? bag[MauiControls.Button.TextProperty] as string ?? ""
            : "";
    }

    private static VisualNode[] Nodes(VisualNode node)
    {
        var children = ChildList(node);
        if (node is MauiReactor.IItemsView view && view.ItemsSource is IEnumerable items)
        {
            var rows = items.OfType<VisualNode>().ToArray();
            if (rows.Length > 0)
            {
                return [..children, ..rows];
            }
        }

        return children;
    }

    private static VisualNode[] ChildList(VisualNode node)
    {
        var value = ChildField(node.GetType())?.GetValue(node);
        return value is IEnumerable items ? [..items.OfType<VisualNode>()] : [];
    }

    private static FieldInfo? ChildField(Type? type)
    {
        while (type is not null)
        {
            var field = type.GetField("_internalChildren", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                ?? type.GetField("_children", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field is not null)
            {
                return field;
            }

            type = type.BaseType;
        }

        return null;
    }
}
