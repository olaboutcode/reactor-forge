namespace ReactorForge.Motion.DSL;

/// <summary>
/// How a color track blends. The names match Reactor.Motion <c>ColorSpace</c>.
/// </summary>
public enum ColorSpace
{
    /// <summary>
    /// Hue takes the short arc. This is the recipe default.
    /// </summary>
    Hsv,

    /// <summary>
    /// Each channel, including alpha, blends in a straight line.
    /// </summary>
    Rgb,
}
