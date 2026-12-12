using System.Runtime.InteropServices;

namespace ReactorForge.Motion.DSL;

/// <summary>
/// A mass-spring-damper. The named values match Reactor.Motion <c>Spring</c>.
/// </summary>
[StructLayout(LayoutKind.Auto)]
public readonly record struct Spring(double Stiffness, double Damping, double Mass)
{
    /// <summary>
    /// Stiffness 180, damping 16, mass 1.
    /// </summary>
    public static Spring Default { get; } = new(180, 16, 1);

    /// <summary>
    /// Stiffness 400, damping 22, mass 1.
    /// </summary>
    public static Spring Snappy { get; } = new(400, 22, 1);

    /// <summary>
    /// Stiffness 90, damping 18, mass 1.
    /// </summary>
    public static Spring Gentle { get; } = new(90, 18, 1);

    /// <summary>
    /// Same as <see cref="Default"/>.
    /// </summary>
    public Spring()
        : this(180, 16, 1)
    {
    }
}
