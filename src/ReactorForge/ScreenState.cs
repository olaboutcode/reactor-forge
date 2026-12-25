using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Per-page bag of local literals, at or under 4 KB. It is not a state manager.
/// </summary>
public sealed class ScreenState
{
    readonly Dictionary<string, JsonNode?> bag = [with(StringComparer.Ordinal)];

    int used;

    internal Internals.RenderFrame Frame { get; } = new();

    internal List<string>? Inputs { get; set; }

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
            state.Write(entry.Key, FromLiteral(entry.Value));
        }

        return state;
    }

    internal JsonNode? Read(string key) => bag.TryGetValue(key, out var value) ? value : null;

    internal bool Holds(string key) => bag.ContainsKey(key);

    internal void Write(string key, JsonNode? value)
    {
        var literal = Require(key, value);
        var next = used - Current(key) + Document.Internals.LocalLiterals.Size(key, literal);
        if (next > Document.Internals.LocalLiterals.Budget)
        {
            throw new FormatException(Document.Internals.LocalLiterals.OverBudget);
        }

        bag[key] = value;
        used = next;
    }

    private int Current(string key) =>
        bag.TryGetValue(key, out var value) && value is not null
            ? Document.Internals.LocalLiterals.Size(key, Require(key, value))
            : 0;

    private static Literal Require(string key, JsonNode? value)
    {
        if (!Document.Internals.LocalLiterals.IsIdentifier(key))
        {
            throw new FormatException($"'{key}' is not an identifier.");
        }

        if (value is JsonValue json)
        {
            var kind = json.GetValueKind();
            if (kind is JsonValueKind.String && json.TryGetValue<string>(out var text) && text is not null)
            {
                return new Literal(new Text(text));
            }

            if ((kind is JsonValueKind.True or JsonValueKind.False) && json.TryGetValue<bool>(out var flag))
            {
                return new Literal(new Flag(flag));
            }

            if (kind is JsonValueKind.Number && json.TryGetValue<double>(out var number))
            {
                return new Literal(new Number(number));
            }
        }

        throw new FormatException($"'{key}' is not a local literal.");
    }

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
