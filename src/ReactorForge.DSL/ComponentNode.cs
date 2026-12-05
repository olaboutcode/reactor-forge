using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ReactorForge.DSL;

/// <summary>One node in a Reactor.Forge document. Empty fields are omitted from JSON.</summary>
[JsonConverter(typeof(ComponentNodeJsonConverter))]
public sealed record class ComponentNode
{
    public required string Name { get; init; }

    public string? Id { get; init; }

    /// <summary>A string path or an expression object. Stored as JSON and not evaluated.</summary>
    public JsonNode? Value { get; init; }

    public string? Items { get; init; }

    /// <summary>An expression object. Stored as JSON and not evaluated.</summary>
    public JsonNode? When { get; init; }

    public IReadOnlyList<ComponentNode> Children { get; init; } = [];

    public IReadOnlyList<JsonObject> Actions { get; init; } = [];

    public IReadOnlyList<JsonObject> Motions { get; init; } = [];

    public JsonObject? Properties { get; init; }

    public JsonObject? State { get; init; }
}
