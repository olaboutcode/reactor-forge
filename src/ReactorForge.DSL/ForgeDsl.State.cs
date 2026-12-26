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
    /// Builds a switch on <paramref name="path"/>. <c>Parse</c> lowers it to a stack of <c>when</c> nodes.
    /// </summary>
    public static StateSwitch State(string path) => StateSwitch.Start(path);

    /// <summary>
    /// Sets a string in the screen state. The state key's type is string.
    /// </summary>
    public static ComponentNode State(this ComponentNode component, string stateKey, string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return State(component, stateKey, new Literal(new Text(text)), "string");
    }

    /// <summary>
    /// Sets a bool in the screen state. The state key's type is bool.
    /// </summary>
    public static ComponentNode State(this ComponentNode component, string stateKey, bool flag) =>
        State(component, stateKey, new Literal(new Flag(flag)), "bool");

    /// <summary>
    /// Sets a number in the screen state. An int is a number.
    /// </summary>
    public static ComponentNode State(this ComponentNode component, string stateKey, int number) =>
        State(component, stateKey, new Literal(new Number(number)), "number");

    /// <summary>
    /// Sets a number in the screen state. A double is a number.
    /// </summary>
    public static ComponentNode State(this ComponentNode component, string stateKey, double number) =>
        State(component, stateKey, new Literal(new Number(number)), "number");

    /// <summary>
    /// Runs <paramref name="command"/> when <paramref name="stateKey"/> changes. The command is set, toggle, or increment.
    /// </summary>
    public static ComponentNode Trigger(this ComponentNode component, string stateKey, Command command)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentException.ThrowIfNullOrEmpty(stateKey);
        if (command is not (Store or ReactorForge.Document.Toggle or ReactorForge.Document.Increment))
        {
            throw new ArgumentException("A trigger stays in the document.", nameof(command));
        }

        var triggers = component.Triggers is null
            ? [with(StringComparer.Ordinal)]
            : new Dictionary<string, Command>(component.Triggers, StringComparer.Ordinal);
        triggers[stateKey] = command;
        return component with
        {
            Triggers = triggers,
        };
    }

    private static ComponentNode State(ComponentNode component, string stateKey, Literal literal, string kind)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentException.ThrowIfNullOrEmpty(stateKey);
        var state = component.State is null
            ? [with(StringComparer.Ordinal)]
            : new Dictionary<string, Literal>(component.State, StringComparer.Ordinal);
        state[stateKey] = literal;
        var types = component.StateTypes is null
            ? [with(StringComparer.Ordinal)]
            : new Dictionary<string, string>(component.StateTypes, StringComparer.Ordinal);
        types[stateKey] = kind;
        return component with
        {
            State = state,
            StateTypes = types,
        };
    }
}
