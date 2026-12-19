#pragma warning disable MA0048 // Cases of one union share this file.

namespace ReactorForge.Document;

/// <summary>
/// A property is a literal, a formula, a thickness, an object, or a component.
/// </summary>
public readonly union PropertyValue(Literal, Expr, Thickness, Fields, ComponentNode);

/// <summary>
/// Padding or margin, in the order left, top, right, bottom.
/// </summary>
public sealed record class Thickness(double Left, double Top, double Right, double Bottom);

/// <summary>
/// An object property. Each field is itself a property value.
/// </summary>
public sealed record class Fields(IReadOnlyDictionary<string, PropertyValue> Values);
