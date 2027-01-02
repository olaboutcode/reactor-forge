using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Remembers the visual built for one page. The next render of the same version returns that visual
/// when the values and the child instances are unchanged.
/// </summary>
internal sealed class RenderFrame
{
    private const char Separator = '\u001e';

    [ThreadStatic]
    private static RenderFrame? _current;

    private readonly Dictionary<string, Kept> _previous = [with(StringComparer.Ordinal)];

    private readonly Dictionary<string, Kept> _next = [with(StringComparer.Ordinal)];

    private readonly Stack<Depth> _stack = [];

    private readonly HashSet<string> _literalKeys = [with(StringComparer.Ordinal)];

    private string? _version;

    private string? _page;

    private JsonNode? _data;

    private int _depth;

    internal static RenderFrame? Current => _current;

    internal bool LiteralOnly { get; private set; }

    internal IReadOnlySet<string> LiteralKeys => _literalKeys;

    internal static RenderFrame? Use(RenderFrame? frame)
    {
        var previous = _current;
        _current = frame;
        return previous;
    }

    internal void Prepare(
        string version,
        string page,
        JsonNode data,
        ForgeRenderReason reason,
        IReadOnlySet<string>? literalKeys)
    {
        var reset = _version is null
            || !string.Equals(_version, version, StringComparison.Ordinal)
            || !string.Equals(_page, page, StringComparison.Ordinal)
            || reason.HasFlag(ForgeRenderReason.PageChanged)
            || reason.HasFlag(ForgeRenderReason.HandlersChanged);
        _previous.Clear();
        if (!reset)
        {
            foreach (var pair in _next)
            {
                _previous.Add(pair.Key, pair.Value);
            }
        }

        _next.Clear();
        _stack.Clear();
        _depth = 0;
        _version = version;
        _page = page;
        LiteralOnly = reason == ForgeRenderReason.LocalLiteral && ReferenceEquals(_data, data);
        _data = data;
        _literalKeys.Clear();
        if (literalKeys is null)
        {
            return;
        }

        foreach (var key in literalKeys)
        {
            _literalKeys.Add(key);
        }
    }

    internal int Enter(string segment)
    {
        var parent = _stack.Count == 0 ? "" : _stack.Peek().Path;
        var path = parent.Length == 0 ? segment : string.Concat(parent, Separator, segment);
        _stack.Push(new Depth(path));
        _depth++;
        return _depth;
    }

    internal void Unwind(int entered)
    {
        while (_depth >= entered)
        {
            Pop(keep: false);
        }
    }

    internal void Drop() => Pop(keep: false);

    internal void Note(string key)
    {
        if (_stack.Count == 0)
        {
            return;
        }

        _stack.Peek().Reads.Add(key);
    }

    internal bool TryTake(JsonNode? scope, ScreenState state, out VisualNode? visual)
    {
        var path = _stack.Peek().Path;
        // A local literal can select a different row element. The previous visual belongs to the previous element.
        if (!LiteralOnly
            || !_previous.TryGetValue(path, out var kept)
            || Hits(kept.Reads)
            || !ReferenceEquals(kept.Hold.Node, scope))
        {
            visual = null;
            return false;
        }

        CopyTree(path, scope, state, retarget: false);
        var depth = _stack.Peek();
        depth.Visual = kept.Visual;
        depth.Print = kept.Print;
        depth.Hold = kept.Hold;
        depth.Children = kept.Children;
        depth.Tokens = kept.Tokens;
        foreach (var read in kept.Reads)
        {
            depth.Reads.Add(read);
        }

        Pop(keep: true);
        visual = kept.Visual;
        return true;
    }

    internal bool TryMatch(
        string print,
        IReadOnlyList<VisualNode> children,
        JsonNode? scope,
        ScreenState state,
        out VisualNode? visual)
    {
        var path = _stack.Peek().Path;
        if (!_previous.TryGetValue(path, out var kept) || !string.Equals(kept.Print, print, StringComparison.Ordinal) || !Same(kept.Children, children))
        {
            visual = null;
            return false;
        }

        kept.Hold.Node = scope;
        kept.Hold.State = state;
        var depth = _stack.Peek();
        depth.Visual = kept.Visual;
        depth.Print = print;
        depth.Hold = kept.Hold;
        depth.Children = kept.Children;
        Pop(keep: true);
        visual = kept.Visual;
        return true;
    }

    internal void Store(VisualNode visual, string print, IReadOnlyList<VisualNode> children, ScopeHold hold)
    {
        var depth = _stack.Peek();
        depth.Visual = visual;
        depth.Print = print;
        depth.Hold = hold;
        depth.Children = [.. children];
        Pop(keep: true);
    }

    internal void ReadNode(ComponentNode node, bool field)
    {
        var depth = _stack.Peek();
        Add(depth, node.ValueFormula);
        Add(depth, node.CaseFormula);
        Add(depth, node.WhenFormula);
        Add(depth, node.KeyFormula);
        Add(depth, node.ItemsFormula);
        Add(depth, node.PropertyFormulas);
        Add(depth, node.CustomFormulas);
        Add(depth, node.Actions);
        if (node.Packed is Style style)
        {
            for (var index = 0; index < style.Formulas.Length; index++)
            {
                Add(depth, style.Formulas[index]);
            }
        }

        if (field && node.Id is { Length: > 0 } id)
        {
            depth.Reads.Add(id);
        }
    }

    internal void Retain(string segment, JsonNode? scope, ScreenState state)
    {
        var path = ChildPath(segment);
        if (_previous.TryGetValue(path, out var kept))
        {
            foreach (var read in kept.Reads)
            {
                _stack.Peek().Reads.Add(read);
            }
        }

        CopyTree(path, scope, state, retarget: true);
    }

    internal bool TokensFor(string segment)
    {
        var path = ChildPath(segment);
        return _next.TryGetValue(path, out var kept) && kept.Tokens;
    }

    internal HashSet<string> ReadsFor(string segment)
    {
        var path = ChildPath(segment);
        return _next.TryGetValue(path, out var kept)
            ? new HashSet<string>(kept.Reads, StringComparer.Ordinal)
            : [with(StringComparer.Ordinal)];
    }

    internal string Describe(ComponentNode node, JsonNode? value, JsonNode scope, ScreenState state)
    {
        var builder = new StringBuilder();
        builder.Append(RuntimeHelpers.GetHashCode(node)).Append('\u001f').Append(node.Name).Append('\u001f');
        builder.Append(value?.ToJsonString() ?? "");
        AppendStyle(builder, node, scope, state);
        AppendFormulas(builder, node.PropertyFormulas, scope, state);
        AppendFormulas(builder, node.CustomFormulas, scope, state);
        AppendActions(builder, node.Actions, scope, state);
        if (UsesToken(node))
        {
            _stack.Peek().Tokens = true;
            builder.Append('\u001f').Append(Tokens.Generation);
        }

        return builder.ToString();
    }

    private void Pop(bool keep)
    {
        var depth = _stack.Pop();
        _depth--;
        if (keep)
        {
            _next[depth.Path] = depth.Keep();
        }

        if (_stack.Count == 0)
        {
            return;
        }

        var parent = _stack.Peek();
        if (keep)
        {
            parent.Tokens |= depth.Tokens;
        }

        foreach (var read in depth.Reads)
        {
            parent.Reads.Add(read);
        }
    }

    private void CopyTree(string path, JsonNode? scope, ScreenState state, bool retarget)
    {
        JsonNode? previous = null;
        if (retarget && _previous.TryGetValue(path, out var root))
        {
            previous = root.Hold.Node;
        }

        foreach (var pair in _previous)
        {
            if (!Under(pair.Key, path))
            {
                continue;
            }

            if (retarget && (previous is null || ReferenceEquals(pair.Value.Hold.Node, previous)))
            {
                pair.Value.Hold.Node = scope;
            }

            pair.Value.Hold.State = state;
            _next[pair.Key] = pair.Value;
        }
    }

    private string ChildPath(string segment)
    {
        var parent = _stack.Peek().Path;
        return parent.Length == 0 ? segment : string.Concat(parent, Separator, segment);
    }

    private bool Hits(HashSet<string> reads)
    {
        foreach (var key in _literalKeys)
        {
            if (reads.Contains(key))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Same(VisualNode[] previous, IReadOnlyList<VisualNode> children)
    {
        if (previous.Length != children.Count)
        {
            return false;
        }

        for (var index = 0; index < previous.Length; index++)
        {
            if (!ReferenceEquals(previous[index], children[index]))
            {
                return false;
            }
        }

        return true;
    }

    private static bool Under(string path, string prefix) =>
        string.Equals(path, prefix, StringComparison.Ordinal)
        || path.StartsWith(prefix + Separator, StringComparison.Ordinal);

    private static void Add(Depth depth, Formula? formula)
    {
        if (formula is null || formula.StateReads.IsDefaultOrEmpty)
        {
            return;
        }

        var reads = formula.StateReads;
        for (var index = 0; index < reads.Length; index++)
        {
            depth.Reads.Add(reads[index]);
        }
    }

    private static void Add(Depth depth, IReadOnlyDictionary<string, Formula>? formulas)
    {
        if (formulas is null)
        {
            return;
        }

        foreach (var formula in formulas.Values)
        {
            Add(depth, formula);
        }
    }

    private static void Add(Depth depth, IReadOnlyList<Document.Action> actions)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            switch (actions[index].Command)
            {
                case Navigate navigate:
                    Add(depth, navigate.Formula);
                    break;
                case Intent intent:
                    Add(depth, intent.Formula);
                    break;
                case Store store:
                    Add(depth, store);
                    break;
                default:
                    break;
            }
        }
    }

    private static void Add(Depth depth, Store store)
    {
        for (var index = 0; index < store.Assignments.Count; index++)
        {
            Add(depth, store.Assignments[index].Formula);
        }
    }

    private static void AppendStyle(StringBuilder builder, ComponentNode node, JsonNode scope, ScreenState state)
    {
        if (node.Packed is not Style style)
        {
            return;
        }

        var slots = style.Slots;
        for (var index = 0; index < slots.Length; index++)
        {
            if (!slots[index].Expression)
            {
                continue;
            }

            builder.Append('\u001f');
            builder.Append(Evaluation.Run(style.Formulas[slots[index].Index], scope, state)?.ToJsonString() ?? "");
        }
    }

    private static void AppendFormulas(
        StringBuilder builder,
        IReadOnlyDictionary<string, Formula>? formulas,
        JsonNode scope,
        ScreenState state)
    {
        if (formulas is null)
        {
            return;
        }

        foreach (var formula in formulas)
        {
            builder.Append('\u001f').Append(formula.Key).Append('=');
            builder.Append(Evaluation.Run(formula.Value, scope, state)?.ToJsonString() ?? "");
        }
    }

    private static void AppendActions(StringBuilder builder, IReadOnlyList<Document.Action> actions, JsonNode scope, ScreenState state)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            switch (actions[index].Command)
            {
                case Navigate navigate when navigate.Formula is { } url:
                    builder.Append('\u001f').Append(Evaluation.Run(url, scope, state)?.ToJsonString() ?? "");
                    break;
                case Intent intent when intent.Formula is { } value:
                    builder.Append('\u001f').Append(Evaluation.Run(value, scope, state)?.ToJsonString() ?? "");
                    break;
                case Store store:
                    AppendStore(builder, store, scope, state);
                    break;
                default:
                    break;
            }
        }
    }

    private static void AppendStore(StringBuilder builder, Store store, JsonNode scope, ScreenState state)
    {
        for (var index = 0; index < store.Assignments.Count; index++)
        {
            var assignment = store.Assignments[index];
            builder.Append('\u001f').Append(assignment.StateKey).Append('=');
            if (assignment.Formula is { } formula)
            {
                builder.Append(Evaluation.Run(formula, scope, state)?.ToJsonString() ?? "");
            }
        }
    }

    private static bool UsesToken(ComponentNode node) =>
        UsesToken(node.ValueFormula)
        || UsesToken(node.CaseFormula)
        || UsesToken(node.WhenFormula)
        || UsesToken(node.KeyFormula)
        || UsesToken(node.PropertyFormulas)
        || UsesToken(node.CustomFormulas)
        || UsesToken(node.Packed as Style)
        || UsesToken(node.Actions);

    private static bool UsesToken(Style? style)
    {
        if (style is null)
        {
            return false;
        }

        for (var index = 0; index < style.Formulas.Length; index++)
        {
            if (UsesToken(style.Formulas[index]))
            {
                return true;
            }
        }

        return false;
    }

    private static bool UsesToken(IReadOnlyDictionary<string, Formula>? formulas)
    {
        if (formulas is null)
        {
            return false;
        }

        foreach (var formula in formulas.Values)
        {
            if (UsesToken(formula))
            {
                return true;
            }
        }

        return false;
    }

    private static bool UsesToken(IReadOnlyList<Document.Action> actions)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            var uses = actions[index].Command switch
            {
                Navigate navigate => UsesToken(navigate.Formula),
                Intent intent => UsesToken(intent.Formula),
                Store store => UsesToken(store),
                _ => false,
            };
            if (uses)
            {
                return true;
            }
        }

        return false;
    }

    private static bool UsesToken(Store store)
    {
        for (var index = 0; index < store.Assignments.Count; index++)
        {
            if (UsesToken(store.Assignments[index].Formula))
            {
                return true;
            }
        }

        return false;
    }

    private static bool UsesToken(Formula? formula)
    {
        if (formula is null || formula.Steps.IsDefaultOrEmpty)
        {
            return false;
        }

        foreach (var step in formula.Steps)
        {
            if (step.Code == Opcode.Token)
            {
                return true;
            }
        }

        for (var index = 0; index < formula.Bodies.Length; index++)
        {
            if (UsesToken(formula.Bodies[index]))
            {
                return true;
            }
        }

        return false;
    }

    private sealed class Depth(string path)
    {
        internal string Path { get; } = path;

        internal HashSet<string> Reads { get; } = [with(StringComparer.Ordinal)];

        internal VisualNode? Visual { get; set; }

        internal string Print { get; set; } = "";

        internal ScopeHold Hold { get; set; } = new();

        internal VisualNode[] Children { get; set; } = [];

        internal bool Tokens { get; set; }

        internal Kept Keep() => new(Visual ?? throw new InvalidOperationException("A reused node has no visual."), Print, Reads, Hold, Children, Tokens);
    }

    private sealed class Kept(VisualNode visual, string print, HashSet<string> reads, ScopeHold hold, VisualNode[] children, bool tokens)
    {
        internal VisualNode Visual { get; } = visual;

        internal string Print { get; } = print;

        internal HashSet<string> Reads { get; } = reads;

        internal ScopeHold Hold { get; } = hold;

        internal VisualNode[] Children { get; } = children;

        internal bool Tokens { get; } = tokens;
    }
}
