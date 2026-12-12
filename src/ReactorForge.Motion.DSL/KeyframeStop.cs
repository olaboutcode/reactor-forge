namespace ReactorForge.Motion.DSL;

/// <summary>
/// One keyframe stop. <paramref name="At"/> is a fraction of the motion, from 0 to 1.
/// A null <paramref name="Easing"/> and a null <paramref name="Curve"/> use the motion easing.
/// </summary>
public sealed record class KeyframeStop<T>(double At, T Value, string? Easing, CubicBezier? Curve);
