#pragma warning disable MA0048 // Cases of one union share this file.

namespace ReactorForge.Document;

/// <summary>
/// A JSON literal. A path and an opcode are not literals.
/// </summary>
public readonly union Literal(Text, Number, Flag);

/// <summary>
/// A string literal.
/// </summary>
public sealed record class Text(string Value);

/// <summary>
/// A numeric literal.
/// </summary>
public sealed record class Number(double Value);

/// <summary>
/// A boolean literal.
/// </summary>
public sealed record class Flag(bool Value);
