namespace ReactorForge.Motion.DSL;

/// <summary>
/// One whole-state keyframe. <paramref name="At"/> is a fraction of the motion.
/// <paramref name="Steps"/> are the calls that set the properties at that stop.
/// </summary>
public sealed record class Keyframe(double At, IReadOnlyList<Step> Steps);
