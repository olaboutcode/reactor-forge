using System.Text.Json.Nodes;
using ReactorForge.Document;

namespace ReactorForge.Internals;

/// <summary>
/// Picks the prototype that builds one collection row.
/// </summary>
internal static class Prototypes
{
    internal static ComponentNode Select(
        IReadOnlyList<ComponentNode> prototypes,
        JsonNode row,
        ScreenState state,
        string items,
        int index)
    {
        if (prototypes.Count == 1 && prototypes[0].CaseFormula is null && !prototypes[0].Default)
        {
            return prototypes[0];
        }

        ComponentNode? fallback = null;
        for (var cursor = 0; cursor < prototypes.Count; cursor++)
        {
            var prototype = prototypes[cursor];
            if (prototype.Default)
            {
                fallback = prototype;
                continue;
            }

            if (prototype.CaseFormula is { } condition
                && Evaluation.IsTrue(Evaluation.Run(condition, row, state), "case"))
            {
                return prototype;
            }
        }

        return fallback ?? throw new FormatException($"{items}[{index}] matched no case.");
    }
}
