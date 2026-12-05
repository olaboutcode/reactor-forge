using System.Text.Json;
using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Parses a document payload and renders a screen from the factories registered with <see cref="Component"/>.
/// </summary>
public static class Forge
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Web);

    static readonly Dictionary<string, Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode>> Registry = [with(StringComparer.Ordinal)];

    public static ForgeDocument Parse(string payload)
    {
        var document = JsonSerializer.Deserialize<ForgeDocument>(payload, Json);
        if (document is null || string.IsNullOrWhiteSpace(document.Version))
        {
            throw new FormatException("A Reactor.Forge document needs a version.");
        }

        RequireNamed(document.Components);
        RequireNamed(document.Screens);
        return Lower(document);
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
            ValueFormula = node.Value is { } value ? Formula.Lower(value) : null,
            WhenFormula = node.When is { } condition ? Formula.Lower(condition) : null,
        };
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
    /// </summary>
    public static void Component(
        string name,
        Func<JsonNode?, IReadOnlyList<VisualNode>, VisualNode> factory)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(factory);
        Registry[name] = factory;
    }

    /// <summary>
    /// Renders <paramref name="screen"/> from <paramref name="document"/> against <paramref name="data"/>.
    /// A false <c>when</c> skips that node and its children. A name in the document's components expands in place.
    /// A registered name is not replaced by a template. <c>items</c> repeats one prototype per element.
    /// The first <c>when</c> that matches builds that row. A child with no <c>when</c> matches the rest.
    /// </summary>
    public static VisualNode? Render(ForgeDocument document, string screen, JsonNode data)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrEmpty(screen);
        ArgumentNullException.ThrowIfNull(data);
        return document.Screens.TryGetValue(screen, out var root)
            ? Render(root, data, document.Components, [with(StringComparer.Ordinal)])
            : throw new InvalidOperationException($"No screen is named '{screen}'.");
    }

    private static VisualNode? Render(
        ComponentNode node,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding)
    {
        if (Skipped(node, scope))
        {
            return null;
        }

        if (Registry.TryGetValue(node.Name, out var factory))
        {
            var value = node.ValueFormula is { } formula ? Evaluation.Run(formula, scope) : null;
            return factory(value, Children(node, scope, templates, expanding));
        }

        return templates.TryGetValue(node.Name, out var template)
            ? Expand(node.Name, template, scope, templates, expanding)
            : throw new InvalidOperationException($"No component is registered for '{node.Name}'.");
    }

    private static VisualNode? Expand(
        string name,
        ComponentNode template,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding)
    {
        if (!expanding.Add(name))
        {
            throw new InvalidOperationException($"Template '{name}' expands itself.");
        }

        try
        {
            return Render(template, scope, templates, expanding);
        }
        finally
        {
            expanding.Remove(name);
        }
    }

    private static bool Skipped(ComponentNode node, JsonNode scope) =>
        node.WhenFormula is { } when && !Evaluation.IsTrue(Evaluation.Run(when, scope));

    private static List<VisualNode> Children(
        ComponentNode node,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding)
    {
        return node.Children.Count == 0
            ? []
            : node.Items is { } items
                ? Rows(node.Children, items, scope, templates, expanding)
                : Once(node, scope, templates, expanding);
    }

    private static List<VisualNode> Rows(
        IReadOnlyList<ComponentNode> prototypes,
        ReactorForge.DSL.Path items,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding)
    {
        if (Evaluation.Read(scope, items.Segments) is not JsonArray array)
        {
            throw new FormatException($"'{items.Key}' is not an array.");
        }

        var rendered = new List<VisualNode>(array.Count);
        foreach (var element in array)
        {
            if (element is JsonNode row && Match(prototypes, row) is { } prototype
                && Render(prototype, row, templates, expanding) is { } child)
            {
                rendered.Add(child);
            }
        }

        return rendered;
    }

    private static ComponentNode? Match(IReadOnlyList<ComponentNode> prototypes, JsonNode row)
    {
        for (var index = 0; index < prototypes.Count; index++)
        {
            var prototype = prototypes[index];
            if (prototype.WhenFormula is not { } when || Evaluation.IsTrue(Evaluation.Run(when, row)))
            {
                return prototype;
            }
        }

        return null;
    }

    private static List<VisualNode> Once(
        ComponentNode node,
        JsonNode scope,
        IReadOnlyDictionary<string, ComponentNode> templates,
        HashSet<string> expanding)
    {
        var rendered = new List<VisualNode>(node.Children.Count);
        for (var index = 0; index < node.Children.Count; index++)
        {
            if (Render(node.Children[index], scope, templates, expanding) is { } child)
            {
                rendered.Add(child);
            }
        }

        return rendered;
    }
}
