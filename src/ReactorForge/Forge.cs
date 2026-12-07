using System.Text.Json;
using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Parses a document payload and renders a screen.
/// Every catalog primitive is already registered, from <c>page</c> and <c>label</c> through <c>hybridWebView</c>.
/// <see cref="Component"/> adds a factory or replaces one, including a layout, <c>collectionView</c>, or a content primitive.
/// An <c>entry</c> with an <c>id</c> seeds screen state from <c>value</c> when that key is empty, and writes each keystroke there.
/// A keystroke renders again only when another node reads that key.
/// A tap that opens a screen calls <see cref="Navigate"/>. A url calls the handler passed to <c>Render</c>.
/// <c>{ "action": "back" }</c> calls the back handler passed to <c>Render</c>, or <see cref="Back"/> when that handler is omitted.
/// A popup action is not invoked.
/// A submit action calls <see cref="Submit"/> with the form name, the field snapshot, the current row, and the screen state.
/// <see cref="Parse"/> returns the cached document when <c>version</c> is unchanged. Screen state is not part of that cache.
/// </summary>
public static class Forge
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Web);

    static readonly Dictionary<string, Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>> Registry = [with(StringComparer.Ordinal)];

    static readonly Dictionary<string, ForgeDocument> Documents = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Reads a document. Paths become segments, expressions become opcodes, and built-in properties become packed records.
    /// An unknown property name throws <see cref="FormatException"/>.
    /// A later payload with the same <c>version</c> returns the cached document, including those opcodes and packed records.
    /// Screen state is not stored.
    /// </summary>
    public static ForgeDocument Parse(string payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var version = VersionOf(payload);
        if (Documents.TryGetValue(version, out var cached))
        {
            return cached;
        }

        var document = JsonSerializer.Deserialize<ForgeDocument>(payload, Json);
        if (document is null || string.IsNullOrWhiteSpace(document.Version))
        {
            throw new FormatException("A Reactor.Forge document needs a version.");
        }

        RequireNamed(document.Components);
        RequireNamed(document.Screens);
        var lowered = Lower(document);
        Documents[version] = lowered;
        return lowered;
    }

    /// <summary>Drops cached documents. Screen state is not stored there.</summary>
    internal static void ClearDocuments() => Documents.Clear();

    private static string VersionOf(string payload)
    {
        using var json = JsonDocument.Parse(payload);
        if (json.RootElement.ValueKind is not JsonValueKind.Object)
        {
            throw new JsonException("A Reactor.Forge document must be a JSON object.");
        }

        if (!json.RootElement.TryGetProperty("version", out var version))
        {
            throw new FormatException("A Reactor.Forge document needs a version.");
        }

        if (version.ValueKind is not JsonValueKind.String)
        {
            throw new JsonException("version must be a string.");
        }

        var text = version.GetString();
        return string.IsNullOrWhiteSpace(text)
            ? throw new FormatException("A Reactor.Forge document needs a version.")
            : text;
    }

    private static ForgeDocument Lower(ForgeDocument document)
    {
        return document with
        {
            Components = Lower(document.Components),
            Screens = Lower(document.Screens),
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
        ComponentNode[]? children = null;
        if (node.Children.Count > 0)
        {
            children = new ComponentNode[node.Children.Count];
            for (var index = 0; index < node.Children.Count; index++)
            {
                children[index] = Lower(node.Children[index]);
            }
        }

        return node with
        {
            Children = children ?? node.Children,
            Actions = Lower(node.Actions),
            ValueFormula = node.Value is { } value ? Formula.Lower(value) : null,
            WhenFormula = node.When is { } condition ? Formula.Lower(condition) : null,
            Packed = node.Properties is { Count: > 0 } properties ? Style.Pack(node.Name, properties) : null,
        };
    }

    private static IReadOnlyList<ReactorForge.DSL.Action> Lower(IReadOnlyList<ReactorForge.DSL.Action> actions)
    {
        if (actions.Count == 0)
        {
            return actions;
        }

        var lowered = new ReactorForge.DSL.Action[actions.Count];
        for (var index = 0; index < actions.Count; index++)
        {
            lowered[index] = Lower(actions[index]);
        }

        return lowered;
    }

    private static ReactorForge.DSL.Action Lower(ReactorForge.DSL.Action action)
    {
        return action.Command is Store store
            ? action with { Command = new Store(Lower(store.Assignments)) }
            : action.Command is Navigate navigate && navigate.Url is { } url
                ? action with { Command = navigate with { Formula = Formula.Lower(url) } }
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

    private static void RequireNamed(IReadOnlyDictionary<string, ComponentNode> nodes)
    {
        foreach (var entry in nodes)
        {
            if (string.IsNullOrWhiteSpace(entry.Key) || string.IsNullOrWhiteSpace(entry.Value.Name))
            {
                throw new FormatException("A Reactor.Forge document entry must be a named component.");
            }
        }
    }

    /// <summary>
    /// Adds a factory for <paramref name="name"/>, or replaces the one already registered.
    /// The factory receives the resolved value and the rendered children.
    /// A replacement for <c>entry</c> does not seed screen state or record keystrokes.
    /// </summary>
    public static void Component(
        string name,
        Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode> factory)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(factory);
        Registry[name] = factory;
    }

    /// <summary>Drops factories added with <see cref="Component"/> and the navigation and submit handlers.</summary>
    internal static void ClearComponents()
    {
        Registry.Clear();
        Navigation.Clear();
        Forms.Clear();
    }

    /// <summary>
    /// Registers the handler a tap calls when the action opens a screen.
    /// The handler receives the screen name, the current row, and the screen state.
    /// A tap with no handler throws <see cref="InvalidOperationException"/>.
    /// </summary>
    public static void Navigate(System.Action<string, JsonNode?, ScreenState> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        Navigation.SetNavigate(handler);
    }

    /// <summary>
    /// Registers the handler a tap calls for <c>{ "action": "back" }</c>.
    /// The handler receives the current row and the screen state. The document does not name a screen.
    /// A tap with no handler throws <see cref="InvalidOperationException"/>.
    /// </summary>
    public static void Back(System.Action<JsonNode?, ScreenState> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        Navigation.SetBack(handler);
    }

    /// <summary>
    /// Registers the handler a submit action calls.
    /// The handler receives the form name, the field snapshot, the current row, and the screen state.
    /// The snapshot is the action's <c>fields</c>, or every <c>entry</c> id on the screen. The values are the screen state for those keys.
    /// A button click or an entry completion runs it. A submit with no handler throws <see cref="InvalidOperationException"/>.
    /// </summary>
    public static void Submit(System.Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        Forms.Set(handler);
    }

    private static Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>? Factory(string name)
    {
        return Registry.TryGetValue(name, out var registered) ? registered
            : Layouts.TryGet(name, out var layout) ? layout
            : Contents.TryGet(name, out var content) ? content
            : null;
    }

    private static bool HasFactory(string name) => Factory(name) is not null;

    private static bool IsField(ComponentNode node)
    {
        return string.Equals(node.Name, "entry", StringComparison.Ordinal)
            && !Registry.ContainsKey(node.Name)
            && !string.IsNullOrEmpty(node.Id);
    }

    /// <summary>
    /// Renders <paramref name="screen"/> from <paramref name="document"/> against <paramref name="data"/>.
    /// A false <c>when</c> skips that node and its children. A name in the document's components expands in place.
    /// A registered name is not replaced by a template. <c>items</c> repeats one prototype per element.
    /// The first <c>when</c> that matches builds that row. A child with no <c>when</c> matches the rest.
    /// A path that starts with <c>state</c> reads <paramref name="state"/> when it is passed, or the screen's initial literals.
    /// A node that sets properties writes those packed records onto the component the factory returned.
    /// A layout primitive places its children on the matching MauiReactor node. A <c>grid</c> with several children places them in two columns.
    /// A <c>page</c>, <c>scrollView</c>, <c>vScrollView</c>, <c>hScrollView</c>, <c>border</c>, <c>contentView</c>, or <c>refreshView</c> with one child uses that child. Several children of one of those hosts, other than <c>page</c>, sit in a <c>vStack</c>. Several children of a <c>page</c> sit in a grid, and a collection or a scroll view takes the remaining height.
    /// <c>collectionView</c> and <c>carouselView</c> show each repeated prototype as an item.
    /// <c>label</c>, <c>button</c>, <c>image</c>, <c>imageButton</c>, <c>entry</c>, <c>editor</c>, <c>searchBar</c>, <c>checkBox</c>, <c>switch</c>, <c>slider</c>, <c>stepper</c>, <c>datePicker</c>, <c>timePicker</c>, <c>picker</c>, <c>radioButton</c>, and <c>progressBar</c> map <c>value</c> onto the matching MauiReactor node.
    /// An <c>entry</c> with an <c>id</c> seeds that screen-state key from <c>value</c> when the bag does not hold it.
    /// Keystrokes write the key and do not render again unless another node reads that key.
    /// A tap that opens a screen calls the handler from <see cref="Navigate"/> with the screen name, the current row, and the screen state.
    /// A url is read from the row, or used as the address when it is a string. A relative url resolves against <paramref name="documentUrl"/>.
    /// The resolved address and the row are passed to <paramref name="openUrl"/>. <paramref name="back"/> handles <c>{ "action": "back" }</c> for this render.
    /// When <paramref name="back"/> is omitted, <see cref="Back"/> is used. A popup action is not invoked.
    /// A submit action calls the handler from <see cref="Submit"/> with the form name, the field snapshot, the current row, and the screen state.
    /// </summary>
    public static VisualNode? Render(
        ForgeDocument document,
        string screen,
        JsonNode data,
        ScreenState? state = null,
        string? documentUrl = null,
        System.Action<string, JsonNode?>? openUrl = null,
        System.Action<JsonNode?, ScreenState>? back = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrEmpty(screen);
        ArgumentNullException.ThrowIfNull(data);
        if (!document.Screens.TryGetValue(screen, out var root))
        {
            throw new InvalidOperationException($"No screen is named '{screen}'.");
        }

        var bag = state ?? ScreenState.From(document, screen);
        var inputs = new List<string>();
        EntryField.Seed(root, data, document.Components, bag, HasFactory, IsField, inputs);
        var link = new Navigation.Link(documentUrl, openUrl, back);
        return Render(root, root, data, document.Components, [with(StringComparer.Ordinal)], bag, inputs, link);
    }

    /// <summary>
    /// Evaluates a <c>set</c> command into <paramref name="state"/> and renders <paramref name="screen"/> again.
    /// The document is not changed.
    /// </summary>
    public static VisualNode? Apply(
        ForgeDocument document,
        string screen,
        JsonNode data,
        ScreenState state,
        ReactorForge.DSL.Command command)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrEmpty(screen);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(state);
        if (command is not Store store)
        {
            throw new InvalidOperationException("Only a set action updates screen state.");
        }

        for (var index = 0; index < store.Assignments.Count; index++)
        {
            var assignment = store.Assignments[index];
            var formula = assignment.Formula ?? Formula.Lower(assignment.Value);
            state.Write(assignment.Key, Evaluation.Run(formula, data, state));
        }

        return Render(document, screen, data, state);
    }

    private static VisualNode? Render(
        ComponentNode node,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link)
    {
        return Skipped(node, scope, state) ? null
            : Factory(node.Name) is { } factory
                ? Visual(node, screen, scope, templates, expanding, state, inputs, link, factory)
                : templates.TryGetValue(node.Name, out var template)
                    ? Expand(node, template, screen, scope, templates, expanding, state, inputs, link)
                    : throw new InvalidOperationException($"No component is registered for '{node.Name}'.");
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
        Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode> factory)
    {
        var evaluated = node.ValueFormula is { } formula ? Evaluation.Run(formula, scope, state) : null;
        var value = IsField(node) && node.Id is { } id ? EntryField.Shown(state, id, evaluated) : evaluated;
        var visual = factory(value, Children(node, screen, scope, templates, expanding, state, inputs, link));
        if (node.Packed is Style packed && !packed.IsEmpty)
        {
            visual = visual.Apply(packed, scope, state);
        }

        if (IsField(node) && visual is MauiReactor.Entry entry)
        {
            EntryField.Listen(entry, node, screen, templates, state, HasFactory);
        }

        Navigation.Listen(visual, node.Actions, scope, state, link);
        Forms.Listen(visual, node.Actions, scope, state, inputs);
        return visual;
    }

    private static VisualNode? Expand(
        ComponentNode use,
        ComponentNode template,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link)
    {
        if (!expanding.Add(use.Name))
        {
            throw new InvalidOperationException($"Template '{use.Name}' expands itself.");
        }

        try
        {
            var visual = Render(template, screen, scope, templates, expanding, state, inputs, link);
            if (visual is not null)
            {
                Navigation.Listen(visual, use.Actions, scope, state, link);
                Forms.Listen(visual, use.Actions, scope, state, inputs);
            }

            return visual;
        }
        finally
        {
            expanding.Remove(use.Name);
        }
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
        Navigation.Link link)
    {
        return node.Children.Count == 0
            ? []
            : node.Items is { } items
                ? Rows(node.Children, items, screen, scope, templates, expanding, state, inputs, link)
                : Once(node, screen, scope, templates, expanding, state, inputs, link);
    }

    private static List<VisualNode> Rows(
        IReadOnlyList<ComponentNode> prototypes,
        ReactorForge.DSL.Path items,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link)
    {
        if (Evaluation.Read(scope, items.Segments, state) is not JsonArray array)
        {
            throw new FormatException($"'{items.Key}' is not an array.");
        }

        var rendered = new List<VisualNode>(array.Count);
        foreach (var element in array)
        {
            if (element is JsonNode row && Match(prototypes, row, state) is { } prototype
                && Render(prototype, screen, row, templates, expanding, state, inputs, link) is { } child)
            {
                rendered.Add(child);
            }
        }

        return rendered;
    }

    private static ComponentNode? Match(IReadOnlyList<ComponentNode> prototypes, JsonNode row, ScreenState state)
    {
        for (var index = 0; index < prototypes.Count; index++)
        {
            var prototype = prototypes[index];
            if (prototype.WhenFormula is not { } when || Evaluation.IsTrue(Evaluation.Run(when, row, state)))
            {
                return prototype;
            }
        }

        return null;
    }

    private static List<VisualNode> Once(
        ComponentNode node,
        ComponentNode screen,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding,
        ScreenState state,
        List<string> inputs,
        Navigation.Link link)
    {
        var rendered = new List<VisualNode>(node.Children.Count);
        for (var index = 0; index < node.Children.Count; index++)
        {
            if (Render(node.Children[index], screen, scope, templates, expanding, state, inputs, link) is { } child)
            {
                rendered.Add(child);
            }
        }

        return rendered;
    }
}
