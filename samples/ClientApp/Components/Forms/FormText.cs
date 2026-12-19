using System.Text.Json.Nodes;

namespace ClientApp.Components.Forms;

/// <summary>
/// The sentence the host shows for a submitted field snapshot.
/// </summary>
internal static class FormText
{
    internal static string Describe(IReadOnlyDictionary<string, JsonNode?> fields)
    {
        if (fields.Count == 0)
        {
            return "no fields";
        }

        var parts = new string[fields.Count];
        var index = 0;
        foreach (var field in fields)
        {
            parts[index] = field.Key + " " + Text(field.Value);
            index++;
        }

        return string.Join(", ", parts);
    }

    private static string Text(JsonNode? value) => value is JsonValue json && json.TryGetValue<string>(out var text) ? text : "";
}
