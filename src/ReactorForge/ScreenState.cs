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

    // Keys named by the page state object. An entry id is not one of these.
    readonly HashSet<string> declared = [with(StringComparer.Ordinal)];

    static readonly HashSet<string> None = [with(StringComparer.Ordinal)];

    readonly HashSet<string> changed = [with(StringComparer.Ordinal)];

    int used;

    bool quiet;

    string mergedVersion = "";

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
        state.mergedVersion = document.Version;
        state.quiet = true;
        state.Adopt(root);
        state.quiet = false;
        state.changed.Clear();
        return state;
    }

    /// <summary>
    /// Merges <paramref name="page"/> when <paramref name="version"/> differs from the last merge.
    /// The type map and the trigger map become that page. A stored value stays when the new type is absent or the value matches it.
    /// A key the previous page declared and this page omits is removed. The merge does not run triggers.
    /// </summary>
    internal void Merge(ComponentNode page, string version)
    {
        if (string.Equals(mergedVersion, version, StringComparison.Ordinal))
        {
            return;
        }

        quiet = true;
        try
        {
            Retire(page);
            Adopt(page);
            mergedVersion = version;
        }
        finally
        {
            quiet = false;
            changed.Clear();
        }
    }

    private void Retire(ComponentNode page)
    {
        foreach (var key in Leaving(page))
        {
            Remove(key);
        }
    }

    private HashSet<string> Leaving(ComponentNode page)
    {
        HashSet<string> drop = [with(StringComparer.Ordinal)];
        var next = page.State;
        foreach (var key in declared)
        {
            if (next is null || !next.ContainsKey(key))
            {
                drop.Add(key);
            }
        }

        if (next is null)
        {
            return drop;
        }

        foreach (var entry in next)
        {
            if (Mismatched(entry.Key, page.StateTypes))
            {
                drop.Add(entry.Key);
            }
        }

        return drop;
    }

    private bool Mismatched(string key, IReadOnlyDictionary<string, string>? nextTypes)
    {
        return bag.TryGetValue(key, out var held)
            && nextTypes is not null
            && nextTypes.TryGetValue(key, out var kind)
            && (AsLiteral(held) is not { } literal || !LocalLiterals.Matches(kind, literal));
    }

    private void Adopt(ComponentNode page)
    {
        types.Clear();
        if (page.StateTypes is { } nextTypes)
        {
            foreach (var entry in nextTypes)
            {
                types[entry.Key] = entry.Value;
            }
        }

        triggers.Clear();
        if (page.Triggers is { } hooks)
        {
            foreach (var entry in hooks)
            {
                triggers[entry.Key] = entry.Value;
            }
        }

        HashSet<string> nextDeclared = [with(StringComparer.Ordinal)];
        if (page.State is { } next)
        {
            foreach (var entry in next)
            {
                if (!bag.ContainsKey(entry.Key))
                {
                    Write(entry.Key, FromLiteral(entry.Value));
                }

                nextDeclared.Add(entry.Key);
            }
        }

        declared.Clear();
        declared.UnionWith(nextDeclared);
    }

    private void Remove(string key)
    {
        if (!bag.Remove(key, out var value) || value is null)
        {
            return;
        }

        var literal = AsLiteral(value) ?? throw new FormatException($"'{key}' is not a local literal.");
        used -= LocalLiterals.Size(key, literal);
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
        return !LocalLiterals.IsIdentifier(key)
            ? throw new FormatException($"'{key}' is not an identifier.")
            : Typed(key, AsLiteral(value) ?? throw new FormatException($"'{key}' is not a local literal."));
    }

    private static Literal? AsLiteral(JsonNode? value) => value is JsonValue json ? LiteralOf(json) : null;

    private static Literal? LiteralOf(JsonValue json)
    {
        var kind = json.GetValueKind();
        return kind is JsonValueKind.String && json.TryGetValue<string>(out var text) && text is not null
            ? new Literal(new Text(text))
            : (kind is JsonValueKind.True or JsonValueKind.False) && json.TryGetValue<bool>(out var flag)
                ? new Literal(new Flag(flag))
                : kind is JsonValueKind.Number && json.TryGetValue<double>(out var number)
                    ? new Literal(new Number(number))
                    : (Literal?)null;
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
