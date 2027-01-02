using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge;

/// <summary>
/// Per-page bag of local literals, at or under 4 KB. It is not a state manager.
/// </summary>
public sealed class ScreenState
{
    readonly Dictionary<string, JsonNode?> bag = [with(StringComparer.Ordinal)];

    readonly Dictionary<string, string> types = [with(StringComparer.Ordinal)];

    readonly Dictionary<string, Document.Command> triggers = [with(StringComparer.Ordinal)];

    static readonly HashSet<string> None = [with(StringComparer.Ordinal)];

    readonly HashSet<string> changed = [with(StringComparer.Ordinal)];

    int used;

    bool quiet;

    internal JsonNode? Scope { get; set; }

    internal bool Fired { get; set; }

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
        if (root.StateTypes is { } declared)
        {
            foreach (var entry in declared)
            {
                state.types[entry.Key] = entry.Value;
            }
        }

        if (root.Triggers is { } hooks)
        {
            foreach (var entry in hooks)
            {
                state.triggers[entry.Key] = entry.Value;
            }
        }

        if (root.State is null)
        {
            return state;
        }

        state.quiet = true;
        foreach (var entry in root.State)
        {
            state.Write(entry.Key, FromLiteral(entry.Value));
        }

        state.quiet = false;
        state.changed.Clear();
        return state;
    }

    internal IReadOnlySet<string> DrainChanged()
    {
        if (changed.Count == 0)
        {
            return None;
        }

        var copy = new HashSet<string>(changed, StringComparer.Ordinal);
        changed.Clear();
        return copy;
    }

    internal void ClearChanged() => changed.Clear();

    internal JsonNode? Read(string key) => bag.TryGetValue(key, out var value) ? value : null;

    internal bool Holds(string key) => bag.ContainsKey(key);

    internal void Write(string key, JsonNode? value)
    {
        var literal = Require(key, value);
        var next = used - Current(key) + LocalLiterals.Size(key, literal);
        if (next > LocalLiterals.Budget)
        {
            throw new FormatException(LocalLiterals.OverBudget);
        }

        var previous = bag.TryGetValue(key, out var old) ? old : null;
        var differs = !JsonNode.DeepEquals(previous, value);
        bag[key] = value;
        used = next;
        if (!differs)
        {
            return;
        }

        changed.Add(key);
        if (!quiet)
        {
            Fire(key);
        }
    }

    private void Fire(string key)
    {
        if (!triggers.TryGetValue(key, out var command))
        {
            return;
        }

        quiet = true;
        Fired = true;
        try
        {
            Internals.BagActions.Run(command, Scope, this);
        }
        finally
        {
            quiet = false;
        }
    }

    private int Current(string key) =>
        bag.TryGetValue(key, out var value) && value is not null
            ? LocalLiterals.Size(key, Require(key, value))
            : 0;

    private Literal Require(string key, JsonNode? value)
    {
        if (!LocalLiterals.IsIdentifier(key))
        {
            throw new FormatException($"'{key}' is not an identifier.");
        }

        if (value is JsonValue json)
        {
            var kind = json.GetValueKind();
            if (kind is JsonValueKind.String && json.TryGetValue<string>(out var text) && text is not null)
            {
                return Typed(key, new Literal(new Text(text)));
            }

            if ((kind is JsonValueKind.True or JsonValueKind.False) && json.TryGetValue<bool>(out var flag))
            {
                return Typed(key, new Literal(new Flag(flag)));
            }

            if (kind is JsonValueKind.Number && json.TryGetValue<double>(out var number))
            {
                return Typed(key, new Literal(new Number(number)));
            }
        }

        throw new FormatException($"'{key}' is not a local literal.");
    }

    private Literal Typed(string key, Literal literal)
    {
        return !types.TryGetValue(key, out var kind) || LocalLiterals.Matches(kind, literal)
            ? literal
            : throw new FormatException($"'{key}' is a {kind}.");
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
