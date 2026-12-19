using System.Runtime.CompilerServices;
using ReactorForge.Document;

namespace ReactorForge.Motion.DSL.Internals;

/// <summary>
/// Motions attached to a node. A <c>with</c> copy does not keep them.
/// </summary>
internal static class MotionTable
{
    private static readonly ConditionalWeakTable<ComponentNode, List<Motion>> Motions = [];

    internal static void Add(ComponentNode node, IReadOnlyList<Motion> motions)
    {
        if (!Motions.TryGetValue(node, out var list))
        {
            list = [];
            Motions.Add(node, list);
        }

        for (var index = 0; index < motions.Count; index++)
        {
            list.Add(motions[index]);
        }
    }

    internal static void Set(ComponentNode node, List<Motion> motions)
    {
        Motions.Remove(node);
        if (motions.Count > 0)
        {
            Motions.Add(node, motions);
        }
    }

    internal static IReadOnlyList<Motion> Get(ComponentNode node) =>
        Motions.TryGetValue(node, out var list) ? list : [];
}
