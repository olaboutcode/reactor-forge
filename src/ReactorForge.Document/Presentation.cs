namespace ReactorForge.Document;

/// <summary>
/// How the host might present a navigated page. The host chooses the transition.
/// </summary>
public enum Presentation
{
    /// <summary>
    /// Pushes the page on the host stack.
    /// </summary>
    Push,

    /// <summary>
    /// Presents the page as a sheet.
    /// </summary>
    Sheet,
}
