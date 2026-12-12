namespace ReactorForge.Motion.DSL;

/// <summary>
/// Which edge a slide travels from or toward.
/// The names match Reactor.Motion <c>SlideFrom</c>.
/// </summary>
public enum SlideFrom
{
    /// <summary>
    /// Negative translation on X.
    /// </summary>
    Left,

    /// <summary>
    /// Positive translation on X.
    /// </summary>
    Right,

    /// <summary>
    /// Negative translation on Y.
    /// </summary>
    Top,

    /// <summary>
    /// Positive translation on Y.
    /// </summary>
    Bottom,
}
