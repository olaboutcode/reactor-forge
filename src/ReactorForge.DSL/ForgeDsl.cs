using System.Collections.Frozen;

namespace ReactorForge.DSL;

/// <summary>
/// Builds a component tree for a Reactor.Forge host.
/// </summary>
public static class ForgeDsl
{
    public static ComponentNode Component(string name)
    {
        return new ComponentNode
        {
            Name = name,
        };
    }

    public static ComponentNode Bind(this ComponentNode component, string name, string expression)
    {
        var bindings = new Dictionary<string, Binding>(component.Bindings, StringComparer.Ordinal)
        {
            [name] = new Binding(expression),
        };

        return component with
        {
            Bindings = bindings.ToFrozenDictionary(StringComparer.Ordinal),
        };
    }

    public static ComponentNode With(this ComponentNode component, params ComponentNode[] children)
    {
        return component with
        {
            Children = children,
        };
    }
}
