using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Mutable screen state. The parsed document keeps the initial literals.
/// </summary>
public sealed class ScreenState
{
    readonly Dictionary<string, JsonNode?> bag = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Copies the initial literals from <paramref name="page"/>.
    /// </summary>
    public static ScreenState From(ForgeDocument document, string page)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrEmpty(page);
        if (!document.Pages.TryGetValue(page, out var root))
        {
            throw new InvalidOperationException($"No page is named '{page}'.");
        }

        var state = new ScreenState();
        if (root.State is null)
        {
            return state;
        }

        foreach (var entry in root.State)
        {
            state.bag[entry.Key] = FromLiteral(entry.Value);
        }

        return state;
    }

    internal JsonNode? Read(string key) => bag.TryGetValue(key, out var value) ? value : null;

    internal bool Holds(string key) => bag.ContainsKey(key);

    internal void Write(string key, JsonNode? value) => bag[key] = value;

    private static JsonValue FromLiteral(Literal literal)
    {
        return literal switch
        {
            Text text => JsonValue.Create(text.Value),
            Number number => JsonValue.Create(number.Value),
            Flag flag => JsonValue.Create(flag.Value),
            _ => null,
        } ?? throw new FormatException("A screen state literal has no value.");
    }
}
