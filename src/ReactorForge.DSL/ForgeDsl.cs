namespace ReactorForge.DSL;

/// <summary>
/// Builds a component tree for a Reactor.Forge host.
/// </summary>
public static partial class ForgeDsl
{
    public static ComponentNode Component(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        return new ComponentNode
        {
            Name = name,
        };
    }

    public static ComponentNode Use(string name) => Component(name);

    /// <summary>
    /// Throws <see cref="FormatException"/> when <paramref name="document"/> is invalid. The message starts with the node path.
    /// </summary>
    public static void Check(ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        DocumentCheck.Check(document);
    }

    /// <summary>
    /// Starts a document. Its version is the ordinal SHA-256 of the components and pages.
    /// </summary>
    public static ForgeDocument Document()
    {
        return new ForgeDocument(
            new Dictionary<string, ComponentNode>(StringComparer.Ordinal),
            new Dictionary<string, ComponentNode>(StringComparer.Ordinal));
    }

    public static ForgeDocument Define(this ForgeDocument document, string name, ComponentNode template)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(template);
        return Add(
            document,
            document.Components,
            name,
            template,
            static (document, components) => document with { Components = components, AssignedVersion = null });
    }

    /// <summary>
    /// Stores <paramref name="body"/> as <paramref name="page"/>.
    /// <paramref name="title"/> is the title the host applies to its own page.
    /// </summary>
    public static ForgeDocument Page(this ForgeDocument document, string page, ComponentNode body, string? title = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(body);
        var node = string.IsNullOrWhiteSpace(title) ? body : body with { Title = title };
        return Add(
            document,
            document.Pages,
            page,
            node,
            static (document, pages) => document with { Pages = pages, AssignedVersion = null });
    }

    private static ForgeDocument Add(
        ForgeDocument document,
        IReadOnlyDictionary<string, ComponentNode> source,
        string name,
        ComponentNode node,
        Func<ForgeDocument, Dictionary<string, ComponentNode>, ForgeDocument> assign)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        var map = new Dictionary<string, ComponentNode>(source, StringComparer.Ordinal);
        return map.TryAdd(name, node)
            ? assign(document, map)
            : throw new ArgumentException($"'{name}' is already in the document.", nameof(name));
    }

    /// <summary>
    /// Reads <paramref name="path"/> from the data document. Inside a row, the row is the scope.
    /// </summary>
    public static Path Path(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return new Path(path);
    }

    public static Expr Lit(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return new Literal(new Text(text));
    }

    public static Expr Lit(double number) => new Literal(new Number(number));

    public static Expr Lit(bool flag) => new Literal(new Flag(flag));

    public static Expr Eq(Expr left, Expr right) => new Eq(left, right);

    public static Expr Ne(Expr left, Expr right) => new Ne(left, right);

    public static Expr Lt(Expr left, Expr right) => new Lt(left, right);

    public static Expr Gt(Expr left, Expr right) => new Gt(left, right);

    /// <summary>
    /// True when <paramref name="text"/> contains <paramref name="part"/>. The check is ordinal.
    /// </summary>
    public static Expr Contains(Expr text, Expr part) => new Contains(text, part);

    /// <summary>
    /// True when <paramref name="text"/> starts with <paramref name="prefix"/>. The check is ordinal.
    /// </summary>
    public static Expr StartsWith(Expr text, Expr prefix) => new StartsWith(text, prefix);

    /// <summary>
    /// True when <paramref name="text"/> ends with <paramref name="suffix"/>. The check is ordinal.
    /// </summary>
    public static Expr EndsWith(Expr text, Expr suffix) => new EndsWith(text, suffix);

    /// <summary>
    /// Lowercase text. The mapping uses the invariant culture.
    /// </summary>
    public static Expr ToLower(Expr text) => new ToLower(text);

    /// <summary>
    /// Uppercase text. The mapping uses the invariant culture.
    /// </summary>
    public static Expr ToUpper(Expr text) => new ToUpper(text);

    /// <summary>
    /// Removes whitespace from both ends.
    /// </summary>
    public static Expr Trim(Expr text) => new Trim(text);

    /// <summary>
    /// The rest of <paramref name="text"/> from <paramref name="start"/>. The start is a whole number from 0.
    /// </summary>
    public static Expr Substring(Expr text, Expr start) => new Substring(text, start, null);

    /// <summary>
    /// <paramref name="length"/> characters of <paramref name="text"/> from <paramref name="start"/>. Both are whole numbers from 0.
    /// </summary>
    public static Expr Substring(Expr text, Expr start, Expr length) => new Substring(text, start, length);

    /// <summary>
    /// Replaces every ordinal match of <paramref name="part"/>. An empty part fails.
    /// </summary>
    public static Expr Replace(Expr text, Expr part, Expr replacement) => new Replace(text, part, replacement);

    /// <summary>
    /// How many characters <paramref name="text"/> has.
    /// </summary>
    public static Expr Length(Expr text) => new Length(text);

    /// <summary>
    /// The first element. The walk stops at 1000 elements.
    /// </summary>
    public static Expr First(Expr items) => new First(items);

    /// <summary>
    /// The last element. The walk stops at 1000 elements.
    /// </summary>
    public static Expr Last(Expr items) => new Last(items);

    /// <summary>
    /// The rest of <paramref name="items"/> from <paramref name="start"/>. The start is a whole number from 0.
    /// </summary>
    public static Expr Slice(Expr items, Expr start) => new Slice(items, start, null);

    /// <summary>
    /// <paramref name="count"/> elements of <paramref name="items"/> from <paramref name="start"/>. A count above 1000 fails.
    /// </summary>
    public static Expr Slice(Expr items, Expr start, Expr count) => new Slice(items, start, count);

    /// <summary>
    /// The first index whose element matches <paramref name="item"/>, or -1. The match is the same as <c>eq</c>.
    /// </summary>
    public static Expr IndexOf(Expr items, Expr item) => new IndexOf(items, item);

    /// <summary>
    /// The distance from zero.
    /// </summary>
    public static Expr Abs(Expr number) => new Abs(number);

    /// <summary>
    /// The nearest integer. A tie rounds away from zero.
    /// </summary>
    public static Expr Round(Expr number) => new Round(number);

    /// <summary>
    /// Keeps <paramref name="number"/> between <paramref name="low"/> and <paramref name="high"/>.
    /// </summary>
    public static Expr Clamp(Expr number, Expr low, Expr high) => new Clamp(number, low, high);

    public static Expr And(params Expr[] terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        return new All(terms);
    }

    public static Expr Or(params Expr[] terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        return new Any(terms);
    }

    public static Expr Not(Expr operand) => new Negate(operand);

    public static Expr Add(Expr left, Expr right) => new Add(left, right);

    public static Expr Sub(Expr left, Expr right) => new Subtract(left, right);

    public static Expr Mul(Expr left, Expr right) => new Mul(left, right);

    public static Expr Div(Expr left, Expr right) => new Div(left, right);

    public static Expr Concat(params Expr[] parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        return new Concat(parts);
    }

    /// <summary>
    /// Chooses <paramref name="whenTrue"/> or <paramref name="whenFalse"/>. This is a value.
    /// </summary>
    public static Expr If(Expr condition, Expr whenTrue, Expr whenFalse) => new Choose(condition, whenTrue, whenFalse);

    public static Expr Coalesce(Expr left, Expr right) => new Coalesce(left, right);

    /// <summary>
    /// Formats <paramref name="value"/> with <paramref name="style"/>. Currency takes an ISO code. Count takes a singular and a plural.
    /// </summary>
    public static Expr Format(Expr value, FormatStyle style, params Expr[] args)
    {
        ArgumentNullException.ThrowIfNull(args);
        Formats.Require(style, args.Length);
        return new Format(value, style, args);
    }

    /// <summary>
    /// Keeps the elements of <paramref name="items"/> whose <paramref name="predicate"/> is true. The element is the scope.
    /// </summary>
    public static Expr Filter(Expr items, Expr predicate) => new Filter(items, predicate);

    /// <summary>
    /// Returns <paramref name="projection"/> for each element of <paramref name="items"/>. The element is the scope.
    /// </summary>
    public static Expr Map(Expr items, Expr projection) => new Map(items, projection);

    /// <summary>
    /// Counts the elements of <paramref name="items"/>.
    /// </summary>
    public static Expr Count(Expr items) => new Count(items, null);

    /// <summary>
    /// Counts the elements of <paramref name="items"/> whose <paramref name="predicate"/> is true. The element is the scope.
    /// </summary>
    public static Expr Count(Expr items, Expr? predicate) => new Count(items, predicate);

    /// <summary>
    /// Totals the numbers in <paramref name="items"/>.
    /// </summary>
    public static Expr Sum(Expr items) => new Sum(items);

    /// <summary>
    /// The smallest number in <paramref name="items"/>.
    /// </summary>
    public static Expr Min(Expr items) => new Min(items);

    /// <summary>
    /// The largest number in <paramref name="items"/>.
    /// </summary>
    public static Expr Max(Expr items) => new Max(items);

    /// <summary>
    /// Names a token. The app resolves <paramref name="name"/> when the node renders.
    /// </summary>
    public static Expr Token(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        return new Token(name);
    }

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
        return new Submit(form, null);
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
    /// Sets the items value. A string path or an expression names the array. A picker reads an array of strings. One child is the row. Several children are cases and one default.
    /// </summary>
    public static ComponentNode Items(this ComponentNode component, Expr items)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component with { Items = items };
    }

    /// <summary>
    /// Names the path evaluated once per row. The string is that row's identity.
    /// </summary>
    public static ComponentNode Key(this ComponentNode component, Path path)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentNullException.ThrowIfNull(path);
        return component with { Key = path };
    }

    /// <summary>
    /// Sets the value. <see cref="Path"/> reads the data document. <see cref="Lit(string)"/> writes characters.
    /// </summary>
    public static ComponentNode Value(this ComponentNode component, Expr expression)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component with
        {
            Value = expression,
        };
    }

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
    /// Sets a property outside the generated table. It does not render.
    /// </summary>
    public static ComponentNode Custom(this ComponentNode component, string name, string literal)
    {
        ArgumentNullException.ThrowIfNull(literal);
        return SetCustom(component, name, new Literal(new Text(literal)));
    }

    /// <summary>
    /// Sets a property outside the generated table. It does not render.
    /// </summary>
    public static ComponentNode Custom(this ComponentNode component, string name, Expr expression) =>
        SetCustom(component, name, expression);

    /// <summary>
    /// Sets an object property outside the generated table. The factory reads the object.
    /// </summary>
    public static ComponentNode Custom(this ComponentNode component, string name, FieldMap fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return SetCustom(component, name, fields.ToFields());
    }

    public static ComponentNode Property(this ComponentNode component, string name, string literal)
    {
        ArgumentNullException.ThrowIfNull(literal);
        return SetProperty(component, name, new Literal(new Text(literal)));
    }

    public static ComponentNode Property(this ComponentNode component, string name, Expr expression) => SetProperty(component, name, expression);

    /// <summary>
    /// Sets an object property. The factory reads the object.
    /// </summary>
    public static ComponentNode Property(this ComponentNode component, string name, FieldMap fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return SetProperty(component, name, fields.ToFields());
    }

    /// <summary>
    /// Starts an object property.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage(
        "Naming",
        "CA1720:Identifier contains type name",
        Justification = "An object property is a JSON object.")]
    public static FieldMap Object() => new();

    public static ComponentNode Id(this ComponentNode component, string id)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentException.ThrowIfNullOrEmpty(id);
        return component with
        {
            Id = id,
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

    public static ComponentNode On(this ComponentNode component, string source, Command command)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentException.ThrowIfNullOrEmpty(source);
        var actions = new Action[component.Actions.Count + 1];
        for (var index = 0; index < component.Actions.Count; index++)
        {
            actions[index] = component.Actions[index];
        }

        actions[^1] = new Action(source, command);
        return component with
        {
            Actions = actions,
        };
    }

    public static ComponentNode With(this ComponentNode component, params ComponentNode[] children)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentNullException.ThrowIfNull(children);
        return component with
        {
            Children = children,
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

    private static ComponentNode SetCustom(ComponentNode component, string name, PropertyValue value)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentNullException.ThrowIfNull(name);
        var custom = component.Custom is null
            ? [with(StringComparer.Ordinal)]
            : new Dictionary<string, PropertyValue>(component.Custom, StringComparer.Ordinal);
        custom[name] = value;
        return component with
        {
            Custom = custom,
        };
    }

    private static ComponentNode SetProperty(ComponentNode component, string name, PropertyValue value)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentException.ThrowIfNullOrEmpty(name);
        var properties = component.Properties is null
            ? [with(StringComparer.Ordinal)]
            : new Dictionary<string, PropertyValue>(component.Properties, StringComparer.Ordinal);
        properties[name] = value;
        return component with
        {
            Properties = properties,
        };
    }
}
