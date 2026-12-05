using System.Text.Json;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Parses a document payload and renders a component from the factories registered with <see cref="Component"/>.
/// </summary>
public static class Forge
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Web);

    static readonly Dictionary<string, Func<ComponentNode, IReadOnlyList<VisualNode>, VisualNode>> Registry = [with(StringComparer.Ordinal)];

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

    /// <summary>Adds a factory for <paramref name="name"/>, or replaces the one already registered.</summary>
    public static void Component(
        string name,
        Func<ComponentNode, IReadOnlyList<VisualNode>, VisualNode> factory)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(factory);
        Registry[name] = factory;
    }

    /// <summary>Renders <paramref name="component"/> with the factory registered for its name.</summary>
    public static VisualNode Render(ComponentNode component)
    {
        ArgumentNullException.ThrowIfNull(component);
        var children = new VisualNode[component.Children.Count];
        for (var index = 0; index < component.Children.Count; index++)
        {
            children[index] = Render(component.Children[index]);
        }

        return Registry.TryGetValue(component.Name, out var factory)
            ? factory(component, children)
            : throw new InvalidOperationException($"No component is registered for '{component.Name}'.");
    }
}
