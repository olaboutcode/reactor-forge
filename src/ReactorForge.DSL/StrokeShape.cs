#pragma warning disable MA0048 // Cases of one union share this file.

namespace ReactorForge.DSL;

/// <summary>The outline of a border. A round rectangle carries <see cref="RoundRectangle.CornerRadius"/>.</summary>
public readonly union StrokeShape(Rectangle, Ellipse, RoundRectangle);

/// <summary>A rectangular outline.</summary>
public sealed record class Rectangle;

/// <summary>An elliptical outline.</summary>
public sealed record class Ellipse;

/// <summary>A rectangle with one corner radius.</summary>
public sealed record class RoundRectangle(double CornerRadius);
