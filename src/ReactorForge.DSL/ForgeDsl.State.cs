namespace ReactorForge.DSL;

/// <summary>
/// Screen state, a state switch, and <c>when</c>, <c>case</c>, and <c>default</c>.
/// </summary>
public static partial class ForgeDsl
{
    /// <summary>
    /// Skips this node and its children when <paramref name="expression"/> is false. A collection row uses <see cref="Case"/> and <see cref="Default"/>.
    /// </summary>
    public static ComponentNode When(this ComponentNode component, Expr expression)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component with
        {
            When = expression,
        };
    }

    /// <summary>
    /// Selects this collection child when <paramref name="expression"/> is true. <see cref="Default"/> is the last child.
    /// </summary>
    public static ComponentNode Case(this ComponentNode component, Expr expression)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component with
        {
            Case = expression,
        };
    }

    /// <summary>
    /// Matches every row the cases did not. It follows the cases, and it is last.
    /// </summary>
    public static ComponentNode Default(this ComponentNode component)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component with
        {
            Default = true,
        };
    }

    /// <summary>
    /// Builds a switch on <paramref name="key"/>. <c>Parse</c> lowers it to a stack of <c>when</c> nodes.
    /// </summary>
    public static StateSwitch State(string key) => StateSwitch.Start(key);

    /// <summary>
    /// Sets an initial screen state literal. It does not render.
    /// </summary>
    public static ComponentNode State(this ComponentNode component, string key, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return State(component, key, new Literal(new Text(value)));
    }

    /// <summary>
    /// Sets an initial screen state literal. It does not render.
    /// </summary>
    public static ComponentNode State(this ComponentNode component, string key, bool value) =>
        State(component, key, new Literal(new Flag(value)));

    /// <summary>
    /// Sets an initial screen state literal. It does not render.
    /// </summary>
    public static ComponentNode State(this ComponentNode component, string key, double value) =>
        State(component, key, new Literal(new Number(value)));

    private static ComponentNode State(ComponentNode component, string key, Literal value)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentException.ThrowIfNullOrEmpty(key);
        var state = component.State is null
            ? [with(StringComparer.Ordinal)]
            : new Dictionary<string, Literal>(component.State, StringComparer.Ordinal);
        state[key] = value;
        return component with
        {
            State = state,
        };
    }
}
