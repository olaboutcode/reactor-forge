namespace ReactorForge.DSL;

/// <summary>
/// One visual switch. <c>Parse</c> lowers it to a <c>vStack</c> of <c>when</c> nodes.
/// </summary>
public sealed class StateSwitch
{
    private readonly string _path;

    private readonly ComponentNode[] _children;

    private StateSwitch(string path, ComponentNode[] children)
    {
        _path = path;
        _children = children;
    }

    internal static StateSwitch Start(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return new StateSwitch(path, []);
    }

    /// <summary>
    /// Shows <paramref name="node"/> when the path equals <paramref name="text"/>.
    /// </summary>
    public StateSwitch Case(string text, ComponentNode node)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Match(node, new Literal(new Text(text)));
    }

    /// <summary>
    /// Shows <paramref name="node"/> when the path equals <paramref name="number"/>.
    /// </summary>
    public StateSwitch Case(double number, ComponentNode node) => Match(node, new Literal(new Number(number)));

    /// <summary>
    /// Shows <paramref name="node"/> when the path equals <paramref name="flag"/>.
    /// </summary>
    public StateSwitch Case(bool flag, ComponentNode node) => Match(node, new Literal(new Flag(flag)));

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
            Value = new Path(state._path),
            Children = state._children,
        };
    }

    private StateSwitch Match(ComponentNode node, Literal value)
    {
        ArgumentNullException.ThrowIfNull(node);
        return Append(node with { Case = new Eq(new Path(_path), value) });
    }

    private StateSwitch Append(ComponentNode branch)
    {
        var next = new ComponentNode[_children.Length + 1];
        for (var index = 0; index < _children.Length; index++)
        {
            next[index] = _children[index];
        }

        next[^1] = branch;
        return new StateSwitch(_path, next);
    }
}
