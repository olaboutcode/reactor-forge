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
    /// Stores <paramref name="body"/> as the page named <paramref name="name"/>.
    /// <paramref name="title"/> is the title the host applies to its own page.
    /// </summary>
    public static ForgeDocument Page(this ForgeDocument document, string name, ComponentNode body, string? title = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(body);
        var node = string.IsNullOrWhiteSpace(title) ? body : body with { Title = title };
        return Add(
            document,
            document.Pages,
            name,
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
    public static ComponentNode Value(this ComponentNode component, Expr value)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component with
        {
            Value = value,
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

    public static ComponentNode With(this ComponentNode component, params ComponentNode[] children)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentNullException.ThrowIfNull(children);
        return component with
        {
            Children = children,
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
