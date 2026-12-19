using System.Text.Json.Serialization;
using ReactorForge.Document.Internals;

namespace ReactorForge.Document;

/// <summary>
/// One node in a Reactor.Forge document. Empty fields are omitted from JSON.
/// </summary>
[JsonConverter(typeof(ComponentNodeJsonConverter))]
public sealed record class ComponentNode
{
    public required string Name { get; init; }

    /// <summary>
    /// The title of a page. The host applies it to the page it already owns.
    /// </summary>
    public string? Title { get; init; }

    public string? Id { get; init; }

    /// <summary>
    /// A path, or an expression. Stored and not evaluated.
    /// </summary>
    public Expr? Value { get; init; }

    /// <summary>
    /// A key path. Its segments are stored on <see cref="Path.Segments"/>.
    /// </summary>
    public Path? Items { get; init; }

    /// <summary>
    /// A path evaluated once per row. The string is that row's identity.
    /// </summary>
    public Expr? Key { get; init; }

    /// <summary>
    /// An expression. Stored and not evaluated.
    /// </summary>
    public Expr? When { get; init; }

    /// <summary>
    /// <see cref="Value"/> lowered to postfix opcodes. Absent when there is no value.
    /// </summary>
    internal Formula? ValueFormula { get; init; }

    /// <summary>
    /// <see cref="When"/> lowered to postfix opcodes. It is not run.
    /// </summary>
    internal Formula? WhenFormula { get; init; }

    /// <summary>
    /// <see cref="Key"/> lowered to postfix opcodes. Absent when there is no key.
    /// </summary>
    internal Formula? KeyFormula { get; init; }

    public IReadOnlyList<ComponentNode> Children { get; init; } = [];

    public IReadOnlyList<Action> Actions { get; init; } = [];

    public IReadOnlyDictionary<string, PropertyValue>? Properties { get; init; }

    public IReadOnlyDictionary<string, Literal>? State { get; init; }

    /// <summary>
    /// Packed property records. <c>Forge.Parse</c> fills this. JSON does not carry it.
    /// </summary>
    [JsonIgnore]
    internal object? Packed { get; init; }

    /// <summary>
    /// Lowered properties of a component that is not a catalog primitive.
    /// <c>Forge.Parse</c> fills this. JSON does not carry it. A thickness stays on <see cref="Properties"/>.
    /// </summary>
    [JsonIgnore]
    internal IReadOnlyDictionary<string, Formula>? PropertyFormulas { get; init; }
}
