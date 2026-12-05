#pragma warning disable MA0048 // Cases of one union share this file.

namespace ReactorForge.DSL;

/// <summary>A property is a literal, a formula, or a thickness.</summary>
public readonly union PropertyValue(Literal, Expr, Thickness);

/// <summary>Padding or margin, in the order left, top, right, bottom.</summary>
public sealed record class Thickness(double Left, double Top, double Right, double Bottom);
