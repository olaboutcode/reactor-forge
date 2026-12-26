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
    /// Names a call the app performs. The view does not perform it. <paramref name="value"/> is evaluated when the action runs.
    /// </summary>
    public static Command Intent(string name, Expr? value = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        return new Intent(name, value);
    }

    /// <summary>
    /// Writes one local literal when the action runs.
    /// A value that is not a string, a number, or a bool fails then.
    /// It does not render.
    /// </summary>
    public static Command Set(string key, Expr value)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        return new Store([new Assignment(key, value)]);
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
