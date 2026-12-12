using System.Runtime.InteropServices;

namespace ReactorForge.Motion.DSL;

/// <summary>
/// Four corner radii, in device-independent pixels.
/// A uniform value uses the same number on every corner.
/// </summary>
[StructLayout(LayoutKind.Auto)]
public readonly record struct Radius(double TopLeft, double TopRight, double BottomLeft, double BottomRight)
{
    /// <summary>
    /// The same radius on every corner.
    /// </summary>
    public static Radius Uniform(double value) => new(value, value, value, value);

    /// <summary>
    /// True when every corner stores the same number.
    /// </summary>
    public bool IsUniform =>
        TopLeft == TopRight && TopRight == BottomLeft && BottomLeft == BottomRight;
}
