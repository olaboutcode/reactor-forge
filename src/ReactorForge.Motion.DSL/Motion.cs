namespace ReactorForge.Motion.DSL;

/// <summary>
/// A Reactor.Motion recipe stored as calls.
/// <paramref name="Target"/> is the child id passed to bind. The recipe itself has no views.
/// A <paramref name="Timeline"/> calls <c>Motion.Timeline</c>. Otherwise <paramref name="Steps"/> run through <c>Motion.Define</c>.
/// </summary>
public sealed record class Motion(string? Target, IReadOnlyList<Step> Steps, Timeline? Timeline = null)
{
    internal Motion Append(Step step) => new(Target, [..Steps, step], Timeline);
}
