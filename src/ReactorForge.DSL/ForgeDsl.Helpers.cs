namespace ReactorForge.DSL;

/// <summary>
/// Tabs, a disclosure, and form fields. Each one is catalog nodes and a state switch.
/// </summary>
public static partial class ForgeDsl
{
    /// <summary>
    /// One tab. <paramref name="stateValue"/> is the state literal and <paramref name="caption"/> is the button text.
    /// </summary>
    public static Tab Tab(string stateValue, string caption, ComponentNode content)
    {
        ArgumentNullException.ThrowIfNull(stateValue);
        ArgumentNullException.ThrowIfNull(caption);
        ArgumentNullException.ThrowIfNull(content);
        // The method Tab shadows the type.
        return DSL.Tab.Create(stateValue, caption, content);
    }

    /// <summary>
    /// Buttons that write <paramref name="stateKey"/>, and a state switch on <c>state.</c> plus that state key. The page root holds the initial literal.
    /// </summary>
    public static ComponentNode Tabs(string stateKey, params Tab[] tabs)
    {
        RequireIdentifier(stateKey, nameof(stateKey));
        ArgumentNullException.ThrowIfNull(tabs);
        if (tabs.Length == 0)
        {
            throw new ArgumentException("Tabs needs a tab.", nameof(tabs));
        }

        var buttons = new ComponentNode[tabs.Length];
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var panel = State("state." + stateKey);
        for (var index = 0; index < tabs.Length; index++)
        {
            var tab = tabs[index] ?? throw new ArgumentNullException(nameof(tabs));
            if (!seen.Add(tab.Value))
            {
                throw new ArgumentException($"Tab '{tab.Value}' is repeated.", nameof(tabs));
            }

            buttons[index] = Button(Lit(tab.Caption)).On("tap", Set(stateKey, Lit(tab.Value)));
            panel = panel.Case(tab.Value, tab.Content);
        }

        return VStack(HStack(buttons).Spacing(8), panel).Spacing(8);
    }

    /// <summary>
    /// A button that toggles <paramref name="stateKey"/>, and the content when that flag is true.
    /// </summary>
    public static ComponentNode Expandable(string stateKey, string caption, ComponentNode content)
    {
        RequireIdentifier(stateKey, nameof(stateKey));
        ArgumentNullException.ThrowIfNull(caption);
        ArgumentNullException.ThrowIfNull(content);
        return VStack(
                Button(Lit(caption)).On("tap", Set(stateKey, Not(Path("state." + stateKey)))),
                State("state." + stateKey).Case(true, content))
            .Spacing(8);
    }

    /// <summary>
    /// An entry whose id and value path are <paramref name="id"/>.
    /// </summary>
    public static ComponentNode Field(string id, string placeholder)
    {
        RequireIdentifier(id, nameof(id));
        ArgumentNullException.ThrowIfNull(placeholder);
        return Entry(Path(id)).Id(id).Placeholder(placeholder);
    }

    /// <summary>
    /// A button that submits <paramref name="form"/>. The field list is omitted.
    /// </summary>
    public static ComponentNode SubmitButton(string caption, string form)
    {
        ArgumentNullException.ThrowIfNull(caption);
        ArgumentException.ThrowIfNullOrEmpty(form);
        return Button(Lit(caption)).On("submit", Submit(form));
    }

    /// <summary>
    /// A button that submits <paramref name="form"/> with <paramref name="fields"/>.
    /// </summary>
    public static ComponentNode SubmitButton(string caption, string form, params string[] fields)
    {
        ArgumentNullException.ThrowIfNull(caption);
        ArgumentException.ThrowIfNullOrEmpty(form);
        ArgumentNullException.ThrowIfNull(fields);
        return Button(Lit(caption)).On("submit", Submit(form, fields));
    }

    /// <summary>
    /// The fields, then a button that submits <paramref name="form"/>. The field list is omitted.
    /// </summary>
    public static ComponentNode Form(string form, string caption, params ComponentNode[] fields)
    {
        ArgumentException.ThrowIfNullOrEmpty(form);
        ArgumentNullException.ThrowIfNull(caption);
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.Length == 0)
        {
            throw new ArgumentException("A form needs a field.", nameof(fields));
        }

        var children = new ComponentNode[fields.Length + 1];
        for (var index = 0; index < fields.Length; index++)
        {
            children[index] = fields[index] ?? throw new ArgumentNullException(nameof(fields));
        }

        children[^1] = SubmitButton(caption, form);
        return VStack(children);
    }

    private static void RequireIdentifier(string identifier, string paramName)
    {
        ArgumentNullException.ThrowIfNull(identifier, paramName);
        if (!LocalLiterals.IsIdentifier(identifier))
        {
            throw new ArgumentException("The key is not an identifier.", paramName);
        }
    }
}
