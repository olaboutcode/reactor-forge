using System.Text.Json;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Parses a document payload and renders a component as a MauiReactor node.
/// </summary>
public static class Forge
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Web);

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

    public static VisualNode Render(
        ComponentNode component,
        IReadOnlyDictionary<string, Func<ComponentNode, IReadOnlyList<VisualNode>, VisualNode>> components)
    {
        var children = new VisualNode[component.Children.Count];
        for (var index = 0; index < component.Children.Count; index++)
        {
            children[index] = Render(component.Children[index], components);
        }

        return components.TryGetValue(component.Name, out var factory)
            ? factory(component, children)
            : throw new InvalidOperationException($"No component is registered for '{component.Name}'.");
    }
}
