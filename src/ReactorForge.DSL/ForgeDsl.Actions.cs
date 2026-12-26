namespace ReactorForge.DSL;

/// <summary>
/// Commands, and the events that run them.
/// </summary>
public static partial class ForgeDsl
{
    /// <summary>
    /// Opens <paramref name="page"/> in the current document. <paramref name="presentation"/> is <see cref="Presentation.Push"/> or <see cref="Presentation.Sheet"/>.
    /// </summary>
    public static Command Navigate(string page, Presentation? presentation = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(page);
        return new Navigate(page, Presentation: presentation);
    }

    /// <summary>
    /// Loads the document at <paramref name="url"/>. A string is that address. A path is read from the tapped row. <paramref name="presentation"/> is <see cref="Presentation.Push"/> or <see cref="Presentation.Sheet"/>.
    /// </summary>
    public static Command Navigate(Expr url, Presentation? presentation = null) => new Navigate(Url: url, Presentation: presentation);

    public static Command Popup(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        return new Popup(name);
    }

    /// <summary>
    /// Names a call the app performs. The view does not perform it. <paramref name="expression"/> is evaluated when the action runs.
    /// </summary>
    public static Command Intent(string name, Expr? expression = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        return new Intent(name, expression);
    }

    /// <summary>
    /// Writes one local literal when the action runs.
    /// A value that is not a string, a number, or a bool fails then.
    /// It does not render.
    /// </summary>
    public static Command Set(string stateKey, Expr expression)
    {
        ArgumentException.ThrowIfNullOrEmpty(stateKey);
        return new Store([new Assignment(stateKey, expression)]);
    }

    /// <summary>
    /// Flips a bool in the screen state. A missing state key starts at false.
    /// </summary>
    public static Command Toggle(string stateKey)
    {
        ArgumentException.ThrowIfNullOrEmpty(stateKey);
        return new Toggle(stateKey);
    }

    /// <summary>
    /// Adds 1 to a number in the screen state. A missing state key starts at 0.
    /// </summary>
    public static Command Increment(string stateKey) => Increment(stateKey, 1);

    /// <summary>
    /// Adds <paramref name="step"/> to a number in the screen state. A missing state key starts at 0.
    /// </summary>
    public static Command Increment(string stateKey, double step)
    {
        ArgumentException.ThrowIfNullOrEmpty(stateKey);
        return double.IsFinite(step)
            ? new Increment(stateKey, step)
            : throw new ArgumentException("The step is a number.", nameof(step));
    }

    /// <summary>
    /// Submits <paramref name="form"/>. The field list is omitted, so the snapshot is every entry id.
    /// </summary>
    public static Command Submit(string form)
    {
        ArgumentException.ThrowIfNullOrEmpty(form);
        return new Submit(form, Fields: null);
    }

    /// <summary>
    /// Submits <paramref name="form"/> with <paramref name="fields"/>. An empty list sends an empty snapshot.
    /// </summary>
    public static Command Submit(string form, params string[] fields)
    {
        ArgumentException.ThrowIfNullOrEmpty(form);
        ArgumentNullException.ThrowIfNull(fields);
        return new Submit(form, fields);
    }

    public static Command Back() => new Back();

    /// <summary>
    /// Listens for a tap and runs <paramref name="command"/>.
    /// </summary>
    public static ComponentNode OnTap(this ComponentNode component, Command command) =>
        Listen(component, "tap", command);

    /// <summary>
    /// Listens for a submit and runs <paramref name="command"/>.
    /// </summary>
    public static ComponentNode OnSubmit(this ComponentNode component, Command command) =>
        Listen(component, "submit", command);

    /// <summary>
    /// Listens for <paramref name="eventName"/> and runs <paramref name="command"/>.
    /// <c>tap</c> calls <see cref="OnTap"/>. <c>submit</c> calls <see cref="OnSubmit"/>.
    /// </summary>
    public static ComponentNode On(this ComponentNode component, string eventName, Command command)
    {
        ArgumentException.ThrowIfNullOrEmpty(eventName);
        return eventName switch
        {
            "tap" => OnTap(component, command),
            "submit" => OnSubmit(component, command),
            _ => Listen(component, eventName, command),
        };
    }

    private static ComponentNode Listen(ComponentNode component, string eventName, Command command)
    {
        ArgumentNullException.ThrowIfNull(component);
        var actions = new Action[component.Actions.Count + 1];
        for (var index = 0; index < component.Actions.Count; index++)
        {
            actions[index] = component.Actions[index];
        }

        actions[^1] = new Action(eventName, command);
        return component with
        {
            Actions = actions,
        };
    }
}
