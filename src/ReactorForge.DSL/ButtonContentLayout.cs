namespace ReactorForge.DSL;

/// <summary>
/// Where a button places its image, and the space between the image and the text.
/// </summary>
public sealed class ButtonContentLayout
{
    /// <summary>
    /// Where the image sits relative to the text.
    /// </summary>
    public enum ImagePosition
    {
        /// <summary>
        /// The image sits to the left of the text.
        /// </summary>
        Left,

        /// <summary>
        /// The image sits above the text.
        /// </summary>
        Top,

        /// <summary>
        /// The image sits to the right of the text.
        /// </summary>
        Right,

        /// <summary>
        /// The image sits below the text.
        /// </summary>
        Bottom,
    }

    /// <summary>
    /// Initializes the image position and the spacing.
    /// </summary>
    public ButtonContentLayout(ImagePosition position, double spacing)
    {
        Position = position;
        Spacing = spacing;
    }

    /// <summary>
    /// Where the image sits.
    /// </summary>
    public ImagePosition Position { get; }

    /// <summary>
    /// The space between the image and the text.
    /// </summary>
    public double Spacing { get; }
}
