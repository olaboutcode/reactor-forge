using System.Globalization;
using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.Expressions;

/// <summary>
/// Draws each element of a walk. An object shows its title. A string or a number shows that value.
/// </summary>
internal static class Lines
{
    static readonly Color Ink = Color.FromArgb("#1C1C1E");

    internal static void Register(ForgeBuilder forge) => forge.RegisterComponent("lines", Draw);

    private static VisualNode Draw(JsonNode? value, IReadOnlyList<VisualNode> _)
    {
        if (value is not JsonArray rows)
        {
            throw new FormatException("lines needs an array.");
        }

        var labels = new VisualNode[rows.Count];
        for (var index = 0; index < rows.Count; index++)
        {
            labels[index] = Component.Label(Text(rows[index])).FontSize(22).TextColor(Ink);
        }

        return Component.VStack(labels).Spacing(4);
    }

    private static string Text(JsonNode? node)
    {
        return node is JsonObject item
            ? Text(item["title"])
            : node is not JsonValue json
                ? ""
                : json.TryGetValue<string>(out var text) && text is not null
                    ? text
                    : json.TryGetValue<double>(out var number)
                        ? number.ToString(CultureInfo.InvariantCulture)
                        : json.TryGetValue<int>(out var whole)
                            ? whole.ToString(CultureInfo.InvariantCulture)
                            : "";
    }
}
