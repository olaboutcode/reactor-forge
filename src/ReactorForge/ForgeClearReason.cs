namespace ReactorForge;

/// <summary>
/// Why the page bag and its place table were dropped.
/// </summary>
public enum ForgeClearReason
{
    /// <summary>
    /// The document URL changed.
    /// </summary>
    Url,

    /// <summary>
    /// The cache policy changed.
    /// </summary>
    CachePolicy,

    /// <summary>
    /// The page name changed.
    /// </summary>
    Page,

    /// <summary>
    /// The view was disposed.
    /// </summary>
    Dispose,
}
