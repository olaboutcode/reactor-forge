namespace ReactorForge.DSL;

/// <summary>
/// One node in the component tree a server sends to a Reactor.Forge client.
/// </summary>
public sealed record Component
{
    public required string Type { get; init; }

    public IReadOnlyList<Component> Children { get; init; } = [];
}
