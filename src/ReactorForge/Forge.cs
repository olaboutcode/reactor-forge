using System.Text.Json;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Parses a component payload and renders it as a MauiReactor node.
/// </summary>
public static class Forge
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Web);

    public static ComponentNode Parse(string payload)
    {
        var component = JsonSerializer.Deserialize<ComponentNode>(payload, Json);
        if (component is null || string.IsNullOrWhiteSpace(component.Name))
        {
            throw new FormatException("Reactor.Forge payload must be a named component.");
        }

        return component;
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

        if (!components.TryGetValue(component.Name, out var factory))
        {
            throw new InvalidOperationException($"No component is registered for '{component.Name}'.");
        }

        return factory(component, children);
    }
}
