namespace ReactorForge.Motion.DSL;

/// <summary>
/// Where a <c>Stagger</c> delay is measured from.
/// The names match Reactor.Motion <c>StaggerFrom</c>.
/// </summary>
public enum StaggerFrom
{
    /// <summary>
    /// Delay is <c>index * step</c>, in bind order.
    /// </summary>
    Start,

    /// <summary>
    /// Delay is the distance from the middle, or from the center of a grid.
    /// </summary>
    Center,

    /// <summary>
    /// Delay is <c>(count - 1 - index) * step</c>, in bind order.
    /// </summary>
    End,
}
