using System.Collections.Frozen;

namespace ReactorForge.DSL;

/// <summary>
/// A registered primitive in the component tree. Bindings point at data. They do not store literal values.
/// </summary>
public sealed record ComponentNode
{
    public required string Name { get; init; }

    public IReadOnlyDictionary<string, Binding> Bindings { get; init; } =
        FrozenDictionary<string, Binding>.Empty;

    public IReadOnlyList<ComponentNode> Children { get; init; } = [];
}
