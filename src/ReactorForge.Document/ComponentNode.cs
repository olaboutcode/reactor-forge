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
    /// A path, or an expression that evaluates to an array. A string in JSON is a path.
    /// </summary>
    public Expr? Items { get; init; }

    /// <summary>
    /// True when the children are row prototypes. A picker reads an array of strings.
    /// </summary>
    internal bool IsCollection =>
        Items is not null && !string.Equals(Name, "picker", StringComparison.Ordinal);

    /// <summary>
    /// A path evaluated once per row. The string is that row's identity.
    /// </summary>
    public Expr? Key { get; init; }

    /// <summary>
    /// Selects this prototype when the expression is true. A node that is not a prototype does not set it.
    /// </summary>
    public Expr? Case { get; init; }

    /// <summary>
    /// Matches every row the cases did not. A collection has one, and it is last.
    /// </summary>
    public bool Default { get; init; }

    /// <summary>
    /// Skips this node when the expression is false. A prototype does not set it.
    /// </summary>
    public Expr? When { get; init; }

    /// <summary>
    /// <see cref="Value"/> lowered to postfix opcodes. Absent when there is no value.
    /// </summary>
    internal Formula? ValueFormula { get; init; }

    /// <summary>
    /// <see cref="Case"/> lowered to postfix opcodes. Absent when there is no case.
    /// </summary>
    internal Formula? CaseFormula { get; init; }

    /// <summary>
    /// <see cref="When"/> lowered to postfix opcodes. It is not run until render.
    /// </summary>
    internal Formula? WhenFormula { get; init; }

    /// <summary>
    /// <see cref="Key"/> lowered to postfix opcodes. Absent when there is no key.
    /// </summary>
    internal Formula? KeyFormula { get; init; }

    /// <summary>
    /// <see cref="Items"/> lowered to postfix opcodes. Absent when there is no items value.
    /// </summary>
    internal Formula? ItemsFormula { get; init; }

    public IReadOnlyList<ComponentNode> Children { get; init; } = [];

    public IReadOnlyList<Action> Actions { get; init; } = [];

    public IReadOnlyDictionary<string, PropertyValue>? Properties { get; init; }

    /// <summary>
    /// Properties outside the generated table. <c>Check</c> validates the names. <c>Render</c> does not interpret the values.
    /// </summary>
    public IReadOnlyDictionary<string, PropertyValue>? Custom { get; init; }

    public IReadOnlyDictionary<string, Literal>? State { get; init; }

    /// <summary>
    /// Optional type of a state key: <c>string</c>, <c>number</c>, or <c>bool</c>. A key with no entry keeps any literal.
    /// </summary>
    public IReadOnlyDictionary<string, string>? StateTypes { get; init; }

    /// <summary>
    /// One document action run when that state key changes. The command is <c>set</c>, <c>toggle</c>, or <c>increment</c>.
    /// </summary>
    public IReadOnlyDictionary<string, Command>? Triggers { get; init; }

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

    /// <summary>
    /// <see cref="Custom"/> literals and expressions lowered to opcodes. JSON does not carry it.
    /// </summary>
    [JsonIgnore]
    internal IReadOnlyDictionary<string, Formula>? CustomFormulas { get; init; }
}
