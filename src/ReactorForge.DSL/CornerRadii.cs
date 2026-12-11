#pragma warning disable MA0048 // Cases of one union share this file.

namespace ReactorForge.DSL;

/// <summary>A corner radius. One number applies to every corner. Distinct corners name each one.</summary>
public readonly union CornerRadii(UniformCorner, DistinctCorners);

/// <summary>The same radius on every corner.</summary>
public sealed record class UniformCorner(double Radius);

/// <summary>A radius for each corner, in the order top left, top right, bottom left, bottom right.</summary>
public sealed record class DistinctCorners(double TopLeft, double TopRight, double BottomLeft, double BottomRight);
