using System.Globalization;
using System.Text.Json.Nodes;

namespace ReactorForge.Internals;

/// <summary>
/// The array a list walks. A path keeps its key in the failure message. Any other expression is named items.
/// </summary>
internal readonly record struct ItemList(string Name, JsonArray Rows)
{
    internal static ItemList Read(ComponentNode node, JsonNode scope, ScreenState state)
    {
        var items = node.Items ?? throw new InvalidOperationException("A list has no items.");
        if (items is Document.Path path)
        {
            var value = node.ItemsFormula is { } formula
                ? Evaluation.Run(formula, scope, state)
                : Evaluation.Read(scope, path.Segments, state);
            return value is JsonArray array
                ? new ItemList(path.Key, array)
                : throw new FormatException($"'{path.Key}' is not an array.");
        }

        if (node.ItemsFormula is not { } expression)
        {
            throw new InvalidOperationException("A list is missing its items formula.");
        }

        var result = Evaluation.Run(expression, scope, state);
        return result is JsonArray rows
            ? new ItemList("items", rows)
            : throw new FormatException("'items' is not an array.");
    }

    internal string At(int index) => $"{Name}[{index.ToString(CultureInfo.InvariantCulture)}]";
}
