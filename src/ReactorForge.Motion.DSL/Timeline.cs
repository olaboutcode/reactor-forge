namespace ReactorForge.Motion.DSL;

/// <summary>
/// Arguments of <c>Motion.Timeline</c>.
/// A <see cref="Beat"/> calls <c>Timeline(configure, id)</c>.
/// Without a beat, the client calls the empty overload and then applies <see cref="Motion.Steps"/>.
/// <paramref name="Duration"/> and <paramref name="Easing"/> are the defaults for beats that did not set their own.
/// </summary>
public sealed record class Timeline(
    uint? Duration,
    string? Easing,
    CubicBezier? Curve,
    uint Delay,
    int Repeat,
    bool Yoyo,
    double Rate,
    bool? ReduceMotion,
    Stagger? Stagger,
    ColorSpace ColorSpace,
    double? Perspective,
    Spring? Spring,
    double SpringVelocity,
    bool Pose,
    Motion? Beat,
    string? Id);
