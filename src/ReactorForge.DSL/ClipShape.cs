#pragma warning disable MA0048 // Cases of one union share this file.

namespace ReactorForge.DSL;

/// <summary>A clip. A rectangle uses width and height. An ellipse uses <see cref="ClipEllipse.RadiusX"/> and <see cref="ClipEllipse.RadiusY"/>.</summary>
public readonly union ClipShape(ClipRectangle, ClipEllipse, ClipRoundRectangle);

/// <summary>A rectangular clip.</summary>
public sealed record class ClipRectangle(double X, double Y, double Width, double Height);

/// <summary>An elliptical clip.</summary>
public sealed record class ClipEllipse(double X, double Y, double RadiusX, double RadiusY);

/// <summary>A rectangular clip with one corner radius.</summary>
public sealed record class ClipRoundRectangle(double X, double Y, double Width, double Height, double CornerRadius);
