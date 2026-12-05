using System.Text.Json.Nodes;

namespace ReactorForge.DSL;

/// <summary>Builds a component tree for a Reactor.Forge host.</summary>
public static class ForgeDsl
{
    public static ComponentNode Component(string name)
    {
        return new ComponentNode
        {
            Name = name,
        };
    }

    public static ComponentNode Value(this ComponentNode component, string path)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component with
        {
            Value = JsonValue.Create(path),
        };
    }

    public static ComponentNode When(this ComponentNode component, JsonNode expression)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentNullException.ThrowIfNull(expression);
        return component with
        {
            When = expression.DeepClone(),
        };
    }

    public static ComponentNode Property(this ComponentNode component, string name, string literal)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentException.ThrowIfNullOrEmpty(name);
        var properties = component.Properties?.DeepClone().AsObject() ?? [];
        properties[name] = JsonValue.Create(literal);
        return component with
        {
            Properties = properties,
        };
    }

    public static ComponentNode With(this ComponentNode component, params ComponentNode[] children)
    {
        ArgumentNullException.ThrowIfNull(component);
        return component with
        {
            Children = children,
        };
    }
}
