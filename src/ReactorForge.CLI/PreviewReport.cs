using System.Globalization;
using System.Text.Json.Nodes;
using ReactorForge.Document.Internals;
using ReactorForge.Internals;
using ScreenState = ReactorForge.ScreenState;
using ComponentNode = ReactorForge.Document.ComponentNode;
using ForgeDocument = ReactorForge.Document.ForgeDocument;

namespace ReactorForge.CLI;

/// <summary>
/// Resolved values for one page. A collection child is evaluated once per row.
/// </summary>
internal static class PreviewReport
{
    internal static string Values(ForgeDocument document, string page, JsonNode? data)
    {
        ArgumentNullException.ThrowIfNull(document);
        var state = ScreenState.From(document, page);
        var lines = new List<string>();
        Walk(document.Pages[page], data, state, "pages." + page, lines);
        return lines.Count == 0 ? "" : string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }

    private static void Walk(ComponentNode node, JsonNode? scope, ScreenState state, string path, List<string> lines)
    {
        Write(node.ValueFormula, scope, state, path + ".value", lines);
        Write(node.WhenFormula, scope, state, path + ".when", lines);
        Write(node.CaseFormula, scope, state, path + ".case", lines);
        Write(node.KeyFormula, scope, state, path + ".key", lines);
        var items = Write(node.ItemsFormula, scope, state, path + ".items", lines);
        if (Skipped(node, scope, state))
        {
            return;
        }

        if (node.IsCollection && items is JsonArray rows)
        {
            Rows(node, rows, state, path, lines);
            return;
        }

        Children(node, scope, state, path, lines);
    }

    private static void Rows(ComponentNode node, JsonArray rows, ScreenState state, string path, List<string> lines)
    {
        var count = Math.Min(rows.Count, 1000);
        for (var row = 0; row < count; row++)
        {
            for (var child = 0; child < node.Children.Count; child++)
            {
                var next = path + ".rows[" + row.ToString(CultureInfo.InvariantCulture) + "].children[" + child.ToString(CultureInfo.InvariantCulture) + "]";
                Walk(node.Children[child], rows[row], state, next, lines);
            }
        }

        if (rows.Count > 1000)
        {
            lines.Add(path + ".items shows 1000 rows.");
        }
    }

    private static void Children(ComponentNode node, JsonNode? scope, ScreenState state, string path, List<string> lines)
    {
        for (var index = 0; index < node.Children.Count; index++)
        {
            Walk(node.Children[index], scope, state, path + ".children[" + index.ToString(CultureInfo.InvariantCulture) + "]", lines);
        }
    }

    private static JsonNode? Write(Formula? formula, JsonNode? scope, ScreenState state, string path, List<string> lines)
    {
        if (formula is null)
        {
            return null;
        }

        var value = Evaluation.Run(formula, scope, state);
        lines.Add(path + " " + (value?.ToJsonString() ?? "null"));
        return value;
    }

    private static bool Skipped(ComponentNode node, JsonNode? scope, ScreenState state) =>
        node.WhenFormula is { } when && !Evaluation.IsTrue(Evaluation.Run(when, scope, state));
}
