using System.Runtime.CompilerServices;
using ReactorForge.Document;

namespace ReactorForge.Motion.DSL.Internals;

/// <summary>
/// The player call on a node. A <c>with</c> copy does not keep it.
/// </summary>
internal static class PlayerTable
{
    private static readonly ConditionalWeakTable<ComponentNode, PlayerCall> Calls = [];

    internal static void Set(ComponentNode node, PlayerCall? call)
    {
        Calls.Remove(node);
        if (call is not null)
        {
            Calls.Add(node, call);
        }
    }

    internal static PlayerCall? Get(ComponentNode node) =>
        Calls.TryGetValue(node, out var call) ? call : null;
}
