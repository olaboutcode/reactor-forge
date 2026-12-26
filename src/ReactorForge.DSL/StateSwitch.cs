namespace ReactorForge.DSL;

/// <summary>
/// One visual switch. <c>Parse</c> lowers it to a <c>vStack</c> of <c>when</c> nodes.
/// </summary>
public sealed class StateSwitch
{
    private readonly string _key;

    private readonly ComponentNode[] _children;

    private StateSwitch(string key, ComponentNode[] children)
    {
        _key = key;
        _children = children;
    }

    internal static StateSwitch Start(string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        return new StateSwitch(key, []);
    }

    /// <summary>
    /// Shows <paramref name="node"/> when the key equals <paramref name="value"/>.
    /// </summary>
    public StateSwitch Case(string value, ComponentNode node)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Match(node, new Literal(new Text(value)));
    }

    /// <summary>
    /// Shows <paramref name="node"/> when the key equals <paramref name="value"/>.
    /// </summary>
    public StateSwitch Case(double value, ComponentNode node) => Match(node, new Literal(new Number(value)));

    /// <summary>
    /// Shows <paramref name="node"/> when the key equals <paramref name="value"/>.
    /// </summary>
    public StateSwitch Case(bool value, ComponentNode node) => Match(node, new Literal(new Flag(value)));

    /// <summary>
    /// Shows <paramref name="node"/> when no case matches. It is optional, and it is last.
    /// </summary>
    public StateSwitch Default(ComponentNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return Append(node with { Default = true });
    }

    /// <summary>
    /// The switch as a node named <c>state</c>.
    /// </summary>
    public static implicit operator ComponentNode(StateSwitch state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return new ComponentNode
        {
            Name = DocumentCheck.SwitchName,
            Value = new Path(state._key),
            Children = state._children,
        };
    }

    private StateSwitch Match(ComponentNode node, Literal value)
    {
        ArgumentNullException.ThrowIfNull(node);
        return Append(node with { Case = new Eq(new Path(_key), value) });
    }

    private StateSwitch Append(ComponentNode branch)
    {
        var next = new ComponentNode[_children.Length + 1];
        for (var index = 0; index < _children.Length; index++)
        {
            next[index] = _children[index];
        }

        next[^1] = branch;
        return new StateSwitch(_key, next);
    }
}
