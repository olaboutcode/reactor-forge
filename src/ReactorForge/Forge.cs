using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MauiReactor;
using ReactorForge.Internals;
using DocumentThickness = ReactorForge.Document.Thickness;
using Style = ReactorForge.Internals.Style;

namespace ReactorForge;

/// <summary>
/// Parses a document payload and renders a page.
/// Every catalog primitive is already registered, from <c>vStack</c> and <c>label</c> through <c>indicatorView</c>.
/// <c>Component</c> adds a factory or replaces one, including a layout, <c>collectionView</c>, or a content primitive.
/// An <c>entry</c> with an <c>id</c> seeds a literal from <c>value</c> when that key is empty. A missing value stores nothing. Keystrokes write that key.
/// A keystroke renders again only when another node reads that key.
/// A navigation calls the handler passed to <c>Render</c> to open a url, show a page, or go back.
/// A missing navigation handler throws when that action runs.
/// A popup action calls the intent handler and the view does not open the popup.
/// A named intent calls that handler with the name and the value, and the view does not perform the call.
/// A submit action calls <see cref="Submit"/> with the form name, the field snapshot, the current row, and the screen state.
/// <see cref="Parse"/> returns the cached document when <c>version</c> is unchanged and something still holds it. Screen state is not part of that cache.
/// </summary>
public static class Forge
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Web);

    static readonly Dictionary<string, ComponentPropertiesFactory> Registry = [with(StringComparer.Ordinal)];

    static readonly Dictionary<string, JsonNode?> NoProperties = [with(StringComparer.Ordinal)];

    static readonly Lock DocumentGate = new();

    static readonly Dictionary<string, WeakReference<ForgeDocument>> Documents = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Reads a document. Paths become segments, expressions become opcodes, and built-in properties become packed records.
    /// An unknown property on a catalog primitive throws <see cref="FormatException"/>.
    /// A custom property keeps its name and value for the factory. A bad custom name throws <see cref="FormatException"/>.
    /// The message starts with the node path, the same text the server check throws.
    /// A name that is not a catalog primitive keeps its properties for the factory.
    /// A later payload with the same <c>version</c> returns the cached document while something still holds it, including those opcodes and packed records.
    /// A document nobody holds can be collected. Screen state is not stored.
    /// <see cref="ForgeBuilder.ConfigureDebug"/> hears a hit or a miss. A null callback builds no event.
    /// </summary>
    public static ForgeDocument Parse(string payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var version = VersionOf(payload);
        if (Live(version) is { } cached)
        {
            DebugHook.Report(ForgeDebugKind.ParseCacheHit, path: version);
            return cached;
        }

        var document = JsonSerializer.Deserialize<ForgeDocument>(payload, Json)
            ?? throw new FormatException(DocumentCheck.MissingVersion);
        DocumentCheck.Check(document);
        var lowered = Lower(document);
        if (MotionHook.Attach is { } attach)
        {
            lowered = attach(lowered, payload);
        }

        var shared = Share(version, lowered);
        if (!ReferenceEquals(shared, lowered))
        {
            DebugHook.Report(ForgeDebugKind.ParseCacheHit, path: version);
            return shared;
        }

        DebugHook.Report(ForgeDebugKind.ParseCacheMiss, path: version);
        return lowered;
    }

    /// <summary>
    /// Drops cached documents. Screen state is not stored there.
    /// </summary>
    internal static void ClearDocuments()
    {
        lock (DocumentGate)
        {
            Documents.Clear();
        }
    }

    /// <summary>
    /// Keeps a document restored from a file so a later <see cref="Parse"/> of that version can return it.
    /// </summary>
    internal static void Remember(ForgeDocument document) => Share(document.Version, document);

    /// <summary>
    /// The lowered document for this payload when something still holds it.
    /// A miss does not parse and does not report a cache event.
    /// </summary>
    internal static ForgeDocument? Find(string payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return Live(VersionOf(payload));
    }

    internal static string VersionOf(string payload)
    {
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(payload));
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("A Reactor.Forge document must be a JSON object.");
        }

        while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                throw new JsonException("A Reactor.Forge document must be a JSON object.");
            }

            var name = reader.GetString();
            if (!reader.Read())
            {
                throw new JsonException("A Reactor.Forge document must be a JSON object.");
            }

            if (!string.Equals(name, "version", StringComparison.Ordinal))
            {
                if (reader.TokenType is JsonTokenType.StartObject or JsonTokenType.StartArray)
                {
                    reader.Skip();
                }

                continue;
            }

            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException("version: version must be a string.");
            }

            var text = reader.GetString();
            return string.IsNullOrWhiteSpace(text)
                ? throw new FormatException(DocumentCheck.MissingVersion)
                : text;
        }

        throw new FormatException(DocumentCheck.MissingVersion);
    }

    private static ForgeDocument? Live(string version)
    {
        lock (DocumentGate)
        {
            if (!Documents.TryGetValue(version, out var weak))
            {
                return null;
            }

            if (weak.TryGetTarget(out var document))
            {
                return document;
            }

            Documents.Remove(version);
            return null;
        }
    }

    private static ForgeDocument Share(string version, ForgeDocument document)
    {
        lock (DocumentGate)
        {
            if (Documents.TryGetValue(version, out var weak) && weak.TryGetTarget(out var cached))
            {
                return cached;
            }

            Documents[version] = new WeakReference<ForgeDocument>(document);
            List<string>? dead = null;
            foreach (var entry in Documents)
            {
                if (!entry.Value.TryGetTarget(out _))
                {
                    dead ??= [];
                    dead.Add(entry.Key);
                }
            }

            if (dead is not null)
            {
                for (var index = 0; index < dead.Count; index++)
                {
                    Documents.Remove(dead[index]);
                }
            }

            return document;
        }
    }

    private static ForgeDocument Lower(ForgeDocument document)
    {
        return document with
        {
            Components = Lower(document.Components),
            Pages = Lower(document.Pages),
        };
    }

    private static Dictionary<string, ComponentNode> Lower(IReadOnlyDictionary<string, ComponentNode> nodes)
    {
        var map = new Dictionary<string, ComponentNode>(StringComparer.Ordinal);
        foreach (var entry in nodes)
        {
            map.Add(entry.Key, Lower(entry.Value));
        }

        return map;
    }

    private static ComponentNode Lower(ComponentNode node)
    {
        var prepared = Prepare(node);
        var properties = prepared.Properties;
        return prepared with
        {
            Actions = Lower(prepared.Actions),
            Triggers = Lower(prepared.Triggers),
            ValueFormula = prepared.Value is { } value ? Formula.Lower(value) : null,
            CaseFormula = prepared.Case is { } choice ? Formula.Lower(choice) : null,
            WhenFormula = prepared.When is { } condition ? Formula.Lower(condition) : null,
            KeyFormula = prepared.Key is { } key ? Formula.Lower(key) : null,
            ItemsFormula = prepared.Items is { } items ? Formula.Lower(items) : null,
            Packed = properties is { Count: > 0 } && PropertyTables.IdOf(prepared.Name) != 0
                ? Style.Pack(prepared.Name, properties)
                : null,
            PropertyFormulas = properties is { Count: > 0 } && PropertyTables.IdOf(prepared.Name) == 0
                ? LowerProperties(properties)
                : null,
            CustomFormulas = prepared.Custom is { Count: > 0 } ? LowerProperties(prepared.Custom) : null,
        };
    }

    private static ComponentNode Prepare(ComponentNode node)
    {
        // Rewrite the switch before its children so each branch when is the formula Render runs.
        var current = DocumentCheck.IsSwitch(node) ? Rewrite(node) : node;
        ComponentNode[]? children = null;
        if (current.Children.Count > 0)
        {
            children = new ComponentNode[current.Children.Count];
            for (var index = 0; index < current.Children.Count; index++)
            {
                children[index] = Lower(current.Children[index]);
            }
        }

        return current with
        {
            Children = children ?? current.Children,
            Properties = LowerComponents(current.Properties),
            Custom = LowerComponents(current.Custom),
        };
    }

    private static ComponentNode Rewrite(ComponentNode node)
    {
        var children = node.Children;
        var matches = new List<Expr>();
        for (var index = 0; index < children.Count; index++)
        {
            if (children[index].Case is { } match)
            {
                matches.Add(match);
            }
        }

        var arms = new ComponentNode[children.Count];
        for (var index = 0; index < children.Count; index++)
        {
            var child = children[index];
            arms[index] = child.Default
                ? child with { Default = false, When = Exclude(matches) }
                : child with { Case = null, When = child.Case };
        }

        return node with
        {
            Name = "vStack",
            Value = null,
            Children = arms,
        };
    }

    private static Expr Exclude(List<Expr> matches) =>
        matches.Count == 1 ? new Negate(matches[0]) : new Negate(new Any(matches));

    private static IReadOnlyDictionary<string, PropertyValue>? LowerComponents(IReadOnlyDictionary<string, PropertyValue>? properties)
    {
        if (properties is null)
        {
            return null;
        }

        Dictionary<string, PropertyValue>? lowered = null;
        foreach (var property in properties)
        {
            if (property.Value is not ComponentNode child)
            {
                continue;
            }

            lowered ??= new Dictionary<string, PropertyValue>(properties, StringComparer.Ordinal);
            lowered[property.Key] = Lower(child);
        }

        return lowered ?? properties;
    }

    private static Dictionary<string, Formula>? LowerProperties(IReadOnlyDictionary<string, PropertyValue>? properties)
    {
        if (properties is null)
        {
            return null;
        }

        var formulas = new Dictionary<string, Formula>(StringComparer.Ordinal);
        foreach (var property in properties)
        {
            switch (property.Value)
            {
                case DocumentThickness:
                    break;
                case Literal literal:
                    formulas.Add(property.Key, Formula.Lower(literal));
                    break;
                case Expr expr:
                    formulas.Add(property.Key, Formula.Lower(expr));
                    break;
                case Fields:
                    break;
                case ComponentNode:
                    break;
                default:
                    throw new FormatException($"Property '{property.Key}' has no value.");
            }
        }

        return formulas;
    }

    private static IReadOnlyList<Document.Action> Lower(IReadOnlyList<Document.Action> actions)
    {
        if (actions.Count == 0)
        {
            return actions;
        }

        var lowered = new Document.Action[actions.Count];
        for (var index = 0; index < actions.Count; index++)
        {
            lowered[index] = Lower(actions[index]);
        }

        return lowered;
    }

    private static Document.Action Lower(Document.Action action)
    {
        return action.Command is Store store
            ? action with { Command = new Store(Lower(store.Assignments)) }
            : action.Command is Navigate navigate && navigate.Url is { } url
                ? action with { Command = navigate with { Formula = Formula.Lower(url) } }
                : action.Command is Intent intent && intent.Value is { } value
                    ? action with { Command = intent with { Formula = Formula.Lower(value) } }
                    : action;
    }

    private static Assignment[] Lower(IReadOnlyList<Assignment> assignments)
    {
        var lowered = new Assignment[assignments.Count];
        for (var index = 0; index < assignments.Count; index++)
        {
            var assignment = assignments[index];
            lowered[index] = assignment with { Formula = Formula.Lower(assignment.Value) };
        }

        return lowered;
    }

    /// <summary>
    /// Adds a factory for <paramref name="name"/>, or replaces the one already registered.
    /// The factory receives the resolved value and the rendered children.
    /// It does not receive the properties map.
    /// A replacement for <c>entry</c> does not seed screen state or record keystrokes.
    /// </summary>
    internal static void Component(string name, ComponentFactory factory)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(factory);
        Component(name, (value, children, _) => factory(value, children));
    }

    /// <summary>
    /// Adds a factory for <paramref name="name"/>, or replaces the one already registered.
    /// The factory receives the resolved value, the rendered children, and the evaluated properties.
    /// A catalog name still applies its packed properties and passes the custom map.
    /// That map is empty when the node sets no custom properties.
    /// A name that is not a catalog primitive receives its properties and its custom properties, and is not packed.
    /// A replacement for <c>entry</c> does not seed screen state or record keystrokes.
    /// </summary>
    internal static void Component(string name, ComponentPropertiesFactory factory)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(factory);
        Registry[name] = factory;
    }

    /// <summary>
    /// Drops factories added with <c>Component</c> and the submit handler.
    /// </summary>
    internal static void ClearComponents()
    {
        Registry.Clear();
        Forms.Clear();
    }

    /// <summary>
    /// Registers the handler a submit action calls.
    /// The handler receives the form name, the field snapshot, the current row, and the screen state.
    /// The snapshot is the action's <c>fields</c>, or every <c>entry</c> id on the screen. The values are the screen state for those keys.
    /// A button click or an entry completion runs it. A submit with no handler throws <see cref="InvalidOperationException"/>.
    /// </summary>
    public static void Submit(Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        Forms.Set(handler);
    }

    private static Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>? Factory(
        ComponentNode node,
        JsonNode scope,
        ScreenState state)
    {
        if (!Registry.TryGetValue(node.Name, out var registered))
        {
            return Layouts.TryGet(node.Name, out var layout) ? layout
                : Contents.TryGet(node.Name, out var content) ? content
                : null;
        }

        var properties = FactoryProperties(node, scope, state);
        return (value, children) => registered(value, children, properties);
    }

    private static Dictionary<string, JsonNode?> FactoryProperties(
        ComponentNode node,
        JsonNode scope,
        ScreenState state)
    {
        var properties = PropertyTables.IdOf(node.Name) == 0
            ? Evaluate(node.PropertyFormulas, node.Properties, scope, state)
            : NoProperties;
        var custom = Evaluate(node.CustomFormulas, node.Custom, scope, state);
        if (ReferenceEquals(custom, NoProperties))
        {
            return properties;
        }

        if (ReferenceEquals(properties, NoProperties))
        {
            return custom;
        }

        foreach (var entry in custom)
        {
            properties.Add(entry.Key, entry.Value);
        }

        return properties;
    }

    private static bool HasFactory(string name) =>
        Registry.ContainsKey(name) || Layouts.TryGet(name, out _) || Contents.TryGet(name, out _);

    private static Dictionary<string, JsonNode?> Evaluate(
        IReadOnlyDictionary<string, Formula>? formulas,
        IReadOnlyDictionary<string, PropertyValue>? properties,
        JsonNode scope,
        ScreenState state)
    {
        if (formulas is null && properties is null)
        {
            return NoProperties;
        }

        var map = new Dictionary<string, JsonNode?>(StringComparer.Ordinal);
        if (formulas is not null)
        {
            foreach (var entry in formulas)
            {
                map.Add(entry.Key, Evaluation.Run(entry.Value, scope, state));
            }
        }

        if (properties is not null)
        {
            foreach (var property in properties)
            {
                if (property.Value is DocumentThickness or Fields)
                {
                    map.Add(property.Key, JsonOf(property.Value, scope, state));
                }
            }
        }

        return map;
    }

    private static JsonNode? JsonOf(PropertyValue value, JsonNode scope, ScreenState state)
    {
        return value switch
        {
            DocumentThickness thickness => ThicknessObject(thickness),
            Literal literal => Evaluation.Run(Formula.Lower(literal), scope, state),
            Expr expr => Evaluation.Run(Formula.Lower(expr), scope, state),
            Fields fields => FieldsObject(fields, scope, state),
            ComponentNode child => JsonSerializer.SerializeToNode(child, Json),
            _ => throw new FormatException("A property has no value."),
        };
    }

    private static JsonObject FieldsObject(Fields fields, JsonNode scope, ScreenState state)
    {
        var map = new JsonObject();
        foreach (var field in fields.Values)
        {
            map[field.Key] = JsonOf(field.Value, scope, state)?.DeepClone();
        }

        return map;
    }

    private static JsonObject ThicknessObject(DocumentThickness thickness)
    {
        return new JsonObject
        {
            ["left"] = JsonValue.Create(thickness.Left),
            ["top"] = JsonValue.Create(thickness.Top),
            ["right"] = JsonValue.Create(thickness.Right),
            ["bottom"] = JsonValue.Create(thickness.Bottom),
        };
    }

    private static bool IsField(ComponentNode node)
    {
        return string.Equals(node.Name, "entry", StringComparison.Ordinal)
            && !Registry.ContainsKey(node.Name)
            && !string.IsNullOrEmpty(node.Id);
    }

    /// <summary>
    /// Renders <paramref name="page"/> from <paramref name="document"/> against <paramref name="data"/>.
    /// A false <c>when</c> skips that node and its children. A prototype uses <c>case</c> or <c>default</c> instead of <c>when</c>.
    /// A node named <c>state</c> whose value is a path is a switch. <c>Parse</c> lowers it to a <c>vStack</c> of <c>when</c> nodes.
    /// A name in the document's components expands in place.
    /// A registered name is not replaced by a template. <c>items</c> is a path or an expression that evaluates to an array. It repeats the matching prototype per element.
    /// The first <c>case</c> that matches builds that row. <c>default</c> matches the rows that remain.
    /// A row that matches nothing, and a null item, throw <see cref="FormatException"/>.
    /// A path that starts with <c>state</c> reads <paramref name="state"/> when it is passed, or the screen's initial literals.
    /// A node that sets properties writes those packed records onto the component the factory returned.
    /// A layout primitive places its children on the matching MauiReactor node. A <c>grid</c> with several children places them in two columns.
    /// A <c>scrollView</c>, <c>vScrollView</c>, <c>hScrollView</c>, <c>border</c>, <c>contentView</c>, or <c>refreshView</c> with one child uses that child. Several children of one of those hosts sit in a <c>vStack</c>.
    /// <c>collectionView</c> and <c>carouselView</c> show each repeated prototype as an item. <c>Header</c>, <c>Footer</c>, and <c>EmptyView</c> can be a component. An indicator template is a component.
    /// <c>label</c>, <c>button</c>, <c>image</c>, <c>imageButton</c>, <c>entry</c>, <c>editor</c>, <c>searchBar</c>, <c>checkBox</c>, <c>switch</c>, <c>slider</c>, <c>stepper</c>, <c>datePicker</c>, <c>timePicker</c>, <c>picker</c>, <c>radioButton</c>, and <c>progressBar</c> map <c>value</c> onto the matching MauiReactor node.
    /// A picker <c>items</c> value evaluates to an array of strings. The value selects a matching choice and is also the title.
    /// An <c>entry</c> with an <c>id</c> seeds that screen-state key from <c>value</c> when the bag does not hold it.
    /// Keystrokes write the key and do not render again unless another node reads that key.
    /// The page entry is that body. Its <c>title</c> stays on the node for the host to apply. When <paramref name="page"/> is omitted and the document has one page, that page is used. Several pages and no name throw <see cref="InvalidOperationException"/>.
    /// A navigation calls <paramref name="onNavigation"/> to open a url, show a page, or go back. The handler receives the row and the screen state. A url is resolved against <paramref name="documentUrl"/> first. A <see cref="Presentation"/> of push or sheet is passed through. Forge does not choose the transition.
    /// A <c>set</c> action on tap writes the screen state and asks the mounted component to render again.
    /// A url, a page, or back with no handler throws <see cref="InvalidOperationException"/>.
    /// A popup action calls <paramref name="onIntent"/> with <see cref="ShowPopup"/>. The view does not open the popup. A missing handler throws <see cref="InvalidOperationException"/>.
    /// An intent action calls <paramref name="onIntent"/> with <see cref="NamedIntent"/>. The value is evaluated. The view does not perform the call. A missing handler throws <see cref="InvalidOperationException"/>.
    /// A submit action calls the handler from <see cref="Submit"/> with the form name, the field snapshot, the current row, and the screen state.
    /// </summary>
    public static VisualNode? Render(
        ForgeDocument document,
        string? page,
        JsonNode data,
        ScreenState? state = null,
        string? documentUrl = null,
        Action<ForgeNavigation>? onNavigation = null,
        Action<ForgeIntent>? onIntent = null) =>
        Render(document, page, data, state, documentUrl, onNavigation, onIntent, ForgeRenderReason.None, null);

    internal static VisualNode? Render(
        ForgeDocument document,
        string? page,
        JsonNode data,
        ScreenState? state,
        string? documentUrl,
        Action<ForgeNavigation>? onNavigation,
        Action<ForgeIntent>? onIntent,
        ForgeRenderReason reason,
        IReadOnlySet<string>? literalKeys)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(data);
        var name = PageName(document, page);
        if (!document.Pages.TryGetValue(name, out var root))
        {
            throw new InvalidOperationException($"No page is named '{name}'.");
        }

        var bag = state ?? ScreenState.From(document, name);
        var inputs = InputsFor(root, data, document.Components, bag, reason);
        var outer = RenderFrame.Use(bag.Frame);
        var paths = Evaluation.Begin();
        try
        {
            bag.Frame.Prepare(document.Version, name, data, reason, literalKeys);
            var link = new Navigation.Link(documentUrl, onNavigation, onIntent);
            return Render(root, root, data, document.Components, [with(StringComparer.Ordinal)], bag, inputs, link, null, 0, name);
        }
        finally
        {
            Evaluation.End(paths);
            RenderFrame.Use(outer);
        }
    }

    private static List<string> InputsFor(
        ComponentNode root,
        JsonNode data,
        IReadOnlyDictionary<string, ComponentNode> templates,
        ScreenState bag,
        ForgeRenderReason reason)
    {
        if (reason == ForgeRenderReason.LocalLiteral && bag.Inputs is { } kept)
        {
            return kept;
        }

        var inputs = new List<string>();
        EntryField.Seed(root, data, templates, bag, HasFactory, IsField, inputs);
        bag.Inputs = inputs;
        return inputs;
    }

    /// <summary>
    /// Evaluates a <c>set</c>, <c>toggle</c>, or <c>increment</c> into <paramref name="state"/> and renders <paramref name="page"/> again.
    /// The document is not changed.
    /// </summary>
    public static VisualNode? Apply(
        ForgeDocument document,
        string page,
        JsonNode data,
        ScreenState state,
        Document.Command command)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrEmpty(page);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(state);
        if (command is not (Store or Toggle or Increment))
        {
            throw new InvalidOperationException("Only a set, toggle, or increment updates screen state.");
        }

        state.Scope = data;
        Internals.BagActions.Run(command, data, state);
        return Render(document, page, data, state);
    }

    private static Dictionary<string, Document.Command>? Lower(IReadOnlyDictionary<string, Document.Command>? triggers)
    {
        if (triggers is null)
        {
            return null;
        }

        var map = new Dictionary<string, Document.Command>(triggers.Count, StringComparer.Ordinal);
        foreach (var entry in triggers)
        {
            map.Add(entry.Key, entry.Value is Store store ? new Store(Lower(store.Assignments)) : entry.Value);
        }

        return map;
    }

    internal static string PageName(ForgeDocument document, string? page)
    {
        if (!string.IsNullOrWhiteSpace(page))
        {
            return page;
        }

        if (document.Pages.Count != 1)
        {
            throw new InvalidOperationException(document.Pages.Count == 0
                ? "The document has no page."
                : "The document has more than one page.");
        }

        foreach (var name in document.Pages.Keys)
        {
            return name;
        }

        throw new InvalidOperationException("The document has no page.");
    }

    private static object? Below(object? own, object? pending) =>
        MotionHook.Chain is { } chain ? chain(own, pending) : pending;

    private static VisualNode ApplyMotion(string? id, VisualNode visual, object? own, object? pending)
    {
        return MotionHook.Bind is not { } bind || (own is null && pending is null)
            ? visual
            : bind(visual, id, own, pending);
    }

    private static VisualNode? Render(
        ComponentNode node,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending,
        int row,
        string segment)
    {
        var frame = RenderFrame.Current;
        var entered = frame?.Enter(segment) ?? 0;
        try
        {
            if (Skipped(node, scope, state))
            {
                frame?.Drop();
                return null;
            }

            if (frame is not null && frame.TryTake(scope, state, out var taken))
            {
                return taken;
            }

            frame?.ReadNode(node, IsField(node));
            return Factory(node, scope, state) is { } factory
                ? Visual(node, screen, scope, templates, expanding, state, inputs, link, pending, row, segment, factory)
                : templates.TryGetValue(node.Name, out var template)
                    ? Expand(node, template, screen, scope, templates, expanding, state, inputs, link, pending, row)
                    : throw new InvalidOperationException($"No component is registered for '{node.Name}'.");
        }
        finally
        {
            if (entered > 0)
            {
                frame!.Unwind(entered);
            }
        }
    }

    private static VisualNode Visual(
        ComponentNode node,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending,
        int row,
        string segment,
        Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode> factory)
    {
        var own = MotionHook.Push?.Invoke(node, row);
        var below = Below(own, pending);
        var evaluated = node.ValueFormula is { } formula ? Evaluation.Run(formula, scope, state) : null;
        var value = IsField(node) && node.Id is { } id ? EntryField.Shown(state, id, evaluated) : evaluated;
        var body = Children(node, screen, scope, templates, expanding, state, inputs, link, below, row);
        var slots = SlotVisuals.Read(node, screen, scope, templates, expanding, state, inputs, link, below, row);
        var matched = slots.Matched(body);
        var frame = RenderFrame.Current;
        var print = frame?.Describe(node, value, scope, state) ?? "";
        return frame is not null && frame.TryMatch(print, matched, scope, state, out var reused)
            ? reused!
            : Present(
            node,
            screen,
            scope,
            templates,
            state,
            inputs,
            link,
            row,
            segment,
            factory,
            value,
            body,
            slots,
            matched,
            print,
            own,
            pending);
    }

    private static VisualNode Present(
        ComponentNode node,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        int row,
        string segment,
        Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode> factory,
        JsonNode? value,
        List<VisualNode> body,
        SlotVisuals slots,
        List<VisualNode> matched,
        string print,
        object? own,
        object? pending)
    {
        var hold = new ScopeHold { Node = scope, State = state };
        var visual = factory(value, body);
        visual = RowCache.Apply(node, visual, state);
        visual = PickerChoices(node, visual, value, scope, state);
        if (node.Packed is Style packed && !packed.IsEmpty)
        {
            visual = visual.Apply(packed, scope, state);
        }

        visual = slots.Attach(visual);
        visual = AttachIndicator(node, visual, screen, scope, templates, state, inputs, link, Below(own, pending), row, hold);
        if (IsField(node) && visual is MauiReactor.Entry entry)
        {
            EntryField.Listen(entry, node, screen, scope, templates, state, HasFactory);
        }

        Navigation.Listen(visual, node.Actions, hold, link);
        StateActions.Listen(visual, node.Actions, hold);
        Forms.Listen(visual, node.Actions, hold, inputs);
        visual = visual.WithKey(node.Id ?? segment);
        visual = PlaceKeep.Attach(visual, node);
        visual = ApplyMotion(node.Id, visual, own, pending);
        RenderFrame.Current?.Store(visual, print, matched, hold);
        return visual;
    }

    private static VisualNode AttachIndicator(
        ComponentNode node,
        VisualNode visual,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending,
        int row,
        ScopeHold hold)
    {
        return ComponentOf(node, "indicatorTemplate") is not { } template || visual is not MauiReactor.IIndicatorView indicator
            ? visual
            : (VisualNode)IndicatorViewExtensions.IndicatorTemplate(indicator, () => Indicator(template, screen, templates, state, inputs, link, pending, row, hold, scope));
    }

    private static VisualNode Indicator(
        ComponentNode template,
        ComponentNode screen,
        IReadOnlyDictionary<string, ComponentNode> templates,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending,
        int row,
        ScopeHold hold,
        JsonNode scope)
    {
        var outer = RenderFrame.Use(null);
        var paths = Evaluation.Begin();
        try
        {
            return Render(template, screen, hold.Node ?? scope, templates, [with(StringComparer.Ordinal)], hold.State ?? state, inputs, link, pending, row, "indicator")
                ?? throw new FormatException("An indicator template needs a component.");
        }
        finally
        {
            Evaluation.End(paths);
            RenderFrame.Use(outer);
        }
    }

    private static ComponentNode? ComponentOf(ComponentNode node, string name) =>
        node.Properties is { } properties && properties.TryGetValue(name, out var value) && value is ComponentNode child
            ? child
            : null;

    private static VisualNode? Expand(
        ComponentNode use,
        ComponentNode template,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending,
        int row)
    {
        if (!expanding.Add(use.Name))
        {
            throw new InvalidOperationException($"Template '{use.Name}' expands itself.");
        }

        try
        {
            var own = MotionHook.Push?.Invoke(use, row);
            var below = Below(own, pending);
            var visual = Render(template, screen, scope, templates, expanding, state, inputs, link, below, row, ">");
            if (visual is null)
            {
                RenderFrame.Current?.Drop();
                return null;
            }

            var frame = RenderFrame.Current;
            VisualNode[] children = [visual];
            var print = frame?.Describe(use, null, scope, state) ?? "";
            if (frame is not null && frame.TryMatch(print, children, scope, state, out var reused))
            {
                return reused;
            }

            var hold = new ScopeHold { Node = scope, State = state };
            Navigation.Listen(visual, use.Actions, hold, link);
            StateActions.Listen(visual, use.Actions, hold);
            Forms.Listen(visual, use.Actions, hold, inputs);
            visual = ApplyMotion(use.Id, visual, own, pending);
            frame?.Store(visual, print, children, hold);
            return visual;
        }
        finally
        {
            expanding.Remove(use.Name);
        }
    }

    private static VisualNode PickerChoices(
        ComponentNode node,
        VisualNode visual,
        JsonNode? value,
        JsonNode scope,
        ScreenState state)
    {
        if (!string.Equals(node.Name, "picker", StringComparison.Ordinal)
            || node.Items is null
            || visual is not MauiReactor.Picker picker)
        {
            return visual;
        }

        var items = ItemList.Read(node, scope, state);
        var choices = new List<object>(items.Rows.Count);
        for (var index = 0; index < items.Rows.Count; index++)
        {
            if (items.Rows[index] is not JsonValue item
                || !item.TryGetValue(out string? text)
                || text is null)
            {
                throw new FormatException($"'{items.Name}' must be an array of strings.");
            }

            choices.Add(text);
        }

        if (choices.Count == 0)
        {
            return picker;
        }

        picker = picker.ItemsSource(choices);
        var selected = Contents.Text(value);
        for (var index = 0; index < choices.Count; index++)
        {
            if (string.Equals(choices[index] as string, selected, StringComparison.Ordinal))
            {
                return picker.SelectedIndex(index);
            }
        }

        return picker;
    }

    private static bool Skipped(ComponentNode node, JsonNode scope, ScreenState state) =>
        node.WhenFormula is { } when && !Evaluation.IsTrue(Evaluation.Run(when, scope, state));

    private static List<VisualNode> Children(
        ComponentNode node,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending,
        int row)
    {
        return node.Children.Count == 0
            ? []
            : node.IsCollection
                ? Rows(node, screen, scope, templates, expanding, state, inputs, link, pending)
                : Once(node, screen, scope, templates, expanding, state, inputs, link, pending, row);
    }

    private static List<VisualNode> Rows(
        ComponentNode node,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending)
    {
        var items = ItemList.Read(node, scope, state);
        if (!RowCache.Applies(node))
        {
            return Indexed(node.Children, items, screen, templates, expanding, state, inputs, link, pending);
        }

        var list = RowCache.Scope(node);
        return node.KeyFormula is { } key
            ? Keyed(node, key, items, list, screen, templates, expanding, state, inputs, link, pending)
            : Stable(node, items, list, screen, templates, expanding, state, inputs, link, pending);
    }

    private static List<VisualNode> Indexed(
        IReadOnlyList<ComponentNode> prototypes,
        ItemList items,
        ComponentNode screen,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending)
    {
        var rendered = new List<VisualNode>(items.Rows.Count);
        for (var index = 0; index < items.Rows.Count; index++)
        {
            rendered.Add(Row(
                prototypes,
                items,
                items.Rows[index],
                index,
                screen,
                templates,
                expanding,
                state,
                inputs,
                link,
                pending,
                IndexSegment(index)));
        }

        return rendered;
    }

    private static List<VisualNode> Keyed(
        ComponentNode node,
        Formula key,
        ItemList items,
        string list,
        ComponentNode screen,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending)
    {
        var rendered = new List<VisualNode>(items.Rows.Count);
        var built = new List<RowCache.Slot>(items.Rows.Count);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var frame = RenderFrame.Current;
        for (var index = 0; index < items.Rows.Count; index++)
        {
            if (items.Rows[index] is not JsonNode item)
            {
                throw new FormatException($"{items.At(index)} is null.");
            }

            var content = item.ToJsonString();
            var prior = RowCache.At(state, list, index);
            var identity = SameKey(prior, content, key, frame) ? prior!.Key : KeyOf(key, item, state);
            if (!seen.Add(identity))
            {
                throw new FormatException($"Duplicate key '{identity}'.");
            }

            if (Kept(prior, identity, content, frame, item, state, built, rendered))
            {
                continue;
            }

            var child = Row(node.Children, items, item, index, screen, templates, expanding, state, inputs, link, pending, identity);
            Remember(state, list, identity, content, frame, child, built, rendered);
        }

        RowCache.Keep(state, list, built);
        return rendered;
    }

    private static List<VisualNode> Stable(
        ComponentNode node,
        ItemList items,
        string list,
        ComponentNode screen,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending)
    {
        var rendered = new List<VisualNode>(items.Rows.Count);
        var built = new List<RowCache.Slot>(items.Rows.Count);
        var frame = RenderFrame.Current;
        for (var index = 0; index < items.Rows.Count; index++)
        {
            if (items.Rows[index] is not JsonNode item)
            {
                throw new FormatException($"{items.At(index)} is null.");
            }

            var identity = IndexSegment(index);
            var content = item.ToJsonString();
            var prior = RowCache.At(state, list, index);
            if (Kept(prior, identity, content, frame, item, state, built, rendered))
            {
                continue;
            }

            var child = Row(node.Children, items, item, index, screen, templates, expanding, state, inputs, link, pending, identity);
            Remember(state, list, identity, content, frame, child, built, rendered);
        }

        RowCache.Keep(state, list, built);
        return rendered;
    }

    private static bool Kept(
        RowCache.Slot? prior,
        string identity,
        string content,
        RenderFrame? frame,
        JsonNode item,
        ScreenState state,
        List<RowCache.Slot> built,
        List<VisualNode> rendered)
    {
        if (prior is null
            || !string.Equals(prior.Key, identity, StringComparison.Ordinal)
            || !prior.Matches(content, Tokens.Generation, frame))
        {
            return false;
        }

        frame?.Retain(identity, item, state);
        prior.KeepVisual();
        built.Add(prior);
        rendered.Add(prior.Visual);
        return true;
    }

    private static void Remember(
        ScreenState state,
        string list,
        string identity,
        string content,
        RenderFrame? frame,
        VisualNode child,
        List<RowCache.Slot> built,
        List<VisualNode> rendered)
    {
        var slot = RowCache.Take(state, list, identity);
        slot.Content = content;
        slot.UsesTokens = frame?.TokensFor(identity) ?? false;
        slot.Tokens = slot.UsesTokens ? Tokens.Generation : 0;
        slot.ReadFrom(frame?.ReadsFor(identity) ?? [with(StringComparer.Ordinal)]);
        var shown = child.WithKey(identity);
        slot.Show(shown);
        built.Add(slot);
        rendered.Add(shown);
    }

    private static bool SameKey(RowCache.Slot? prior, string content, Formula key, RenderFrame? frame)
    {
        if (prior is null || !string.Equals(prior.Content, content, StringComparison.Ordinal))
        {
            return false;
        }

        if (frame is not { LiteralOnly: true } || key.StateReads.IsDefaultOrEmpty)
        {
            return true;
        }

        var reads = key.StateReads;
        for (var index = 0; index < reads.Length; index++)
        {
            if (frame.LiteralKeys.Contains(reads[index]))
            {
                return false;
            }
        }

        return true;
    }

    private static VisualNode Row(
        IReadOnlyList<ComponentNode> prototypes,
        ItemList items,
        JsonNode? element,
        int index,
        ComponentNode screen,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending,
        string segment)
    {
        if (element is not JsonNode item)
        {
            throw new FormatException($"{items.At(index)} is null.");
        }

        var prototype = Prototypes.Select(prototypes, item, state, items.Name, index);
        return Render(prototype, screen, item, templates, expanding, state, inputs, link, pending, index, segment)
            ?? throw new FormatException($"{items.At(index)} matched no case.");
    }

    private static string KeyOf(Formula formula, JsonNode row, ScreenState state)
    {
        var value = Evaluation.Run(formula, row, state);
        return value is JsonValue literal && literal.TryGetValue(out string? text) && text is not null
            ? text
            : throw new FormatException("A collection key must be a string.");
    }

    private static List<VisualNode> Once(
        ComponentNode node,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link,
        object? pending,
        int row)
    {
        var rendered = new List<VisualNode>(node.Children.Count);
        for (var index = 0; index < node.Children.Count; index++)
        {
            var child = node.Children[index];
            var segment = child.Id ?? IndexSegment(index);
            if (Render(child, screen, scope, templates, expanding, state, inputs, link, pending, row, segment) is { } visual)
            {
                rendered.Add(visual);
            }
        }

        return rendered;
    }

    private static string IndexSegment(int index) => index.ToString(CultureInfo.InvariantCulture);

    private readonly record struct SlotVisuals(VisualNode? Header, VisualNode? Footer, VisualNode? Empty)
    {
        internal static SlotVisuals Read(
            ComponentNode node,
            ComponentNode screen,
            JsonNode scope,
            IReadOnlyDictionary<string, ComponentNode> templates,
            HashSet<string> expanding,
            ScreenState state,
            List<string> inputs,
            Navigation.Link link,
            object? pending,
            int row)
        {
            return !RowCache.Applies(node)
                ? default
                : new SlotVisuals(
                One(node, "header", screen, scope, templates, expanding, state, inputs, link, pending, row),
                One(node, "footer", screen, scope, templates, expanding, state, inputs, link, pending, row),
                    One(node, "emptyView", screen, scope, templates, expanding, state, inputs, link, pending, row));
        }

        internal List<VisualNode> Matched(List<VisualNode> body)
        {
            var matched = new List<VisualNode>(body.Count + 3);
            matched.AddRange(body);
            Add(matched, Header);
            Add(matched, Footer);
            Add(matched, Empty);
            return matched;
        }

        internal VisualNode Attach(VisualNode visual)
        {
            if (visual is not IStructuredItemsView)
            {
                return visual;
            }

            visual = Apply(visual, Header, static (items, child) => StructuredItemsViewExtensions.Header(items, child));
            visual = Apply(visual, Footer, static (items, child) => StructuredItemsViewExtensions.Footer(items, child));
            return Apply(visual, Empty, static (items, child) => ItemsViewExtensions.EmptyView(items, child));
        }

        private static VisualNode? One(
            ComponentNode node,
            string name,
            ComponentNode screen,
            JsonNode scope,
            IReadOnlyDictionary<string, ComponentNode> templates,
            HashSet<string> expanding,
            ScreenState state,
            List<string> inputs,
            Navigation.Link link,
            object? pending,
            int row)
        {
            return ComponentOf(node, name) is not { } child
                ? null
                : Render(child, screen, scope, templates, expanding, state, inputs, link, pending, row, name)
                    ?? throw new FormatException($"Property '{name}' needs a component.");
        }

        private static void Add(List<VisualNode> matched, VisualNode? child)
        {
            if (child is not null)
            {
                matched.Add(child);
            }
        }

        private static VisualNode Apply(
            VisualNode visual,
            VisualNode? child,
            Func<IStructuredItemsView, VisualNode, IStructuredItemsView> apply)
        {
            return child is null || visual is not IStructuredItemsView items
                ? visual
                : (VisualNode)apply(items, child);
        }
    }
}
