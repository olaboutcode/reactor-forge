namespace ReactorForge;

/// <summary>
/// Which remembered place was written back onto a node.
/// </summary>
public enum ForgePlace
{
    /// <summary>
    /// A collection scroll offset.
    /// </summary>
    Scroll,

    /// <summary>
    /// An entry that still had focus.
    /// </summary>
    Focus,

    /// <summary>
    /// A carousel index.
    /// </summary>
    Carousel,
}
