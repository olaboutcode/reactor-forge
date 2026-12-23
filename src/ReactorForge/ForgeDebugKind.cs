namespace ReactorForge;

/// <summary>
/// Which decision a <see cref="ForgeDebugEvent"/> describes.
/// </summary>
public enum ForgeDebugKind
{
    /// <summary>
    /// <c>Parse</c> returned the lowered document already stored for that version.
    /// </summary>
    ParseCacheHit,

    /// <summary>
    /// <c>Parse</c> lowered a version it had not stored.
    /// </summary>
    ParseCacheMiss,

    /// <summary>
    /// A caller built the tree, or left the tree that was already showing.
    /// </summary>
    RenderStarted,

    /// <summary>
    /// A load or a render failed. The phase may still be <see cref="Rendered"/> when a stored page stays up.
    /// </summary>
    RenderFailed,

    /// <summary>
    /// A stored scroll, focus, or carousel index was written onto a node id.
    /// </summary>
    PositionRestored,

    /// <summary>
    /// The page bag was dropped. The place table for that page is dropped at the same time.
    /// </summary>
    LocalLiteralsCleared,
}
