namespace ReactorForge;

/// <summary>
/// Why <see cref="ForgeDebugKind.RenderStarted"/> ran. Several flags can be set when one render covers them.
/// </summary>
[Flags]
public enum ForgeRenderReason
{
    /// <summary>
    /// No flag is set.
    /// </summary>
    None = 0,

    /// <summary>
    /// The view had no structure and loaded one.
    /// </summary>
    FirstLoad = 1,

    /// <summary>
    /// A fetch returned a different version, so the page was built again.
    /// </summary>
    VersionChanged = 2,

    /// <summary>
    /// A fetch returned the version already showing, so that tree stayed.
    /// </summary>
    VersionUnchanged = 4,

    /// <summary>
    /// The data document changed. The structure was not fetched.
    /// </summary>
    DataChanged = 8,

    /// <summary>
    /// The page name changed.
    /// </summary>
    PageChanged = 16,

    /// <summary>
    /// <c>OnNavigation</c> or <c>OnIntent</c> changed.
    /// </summary>
    HandlersChanged = 32,

    /// <summary>
    /// A data callback finished and the loaded structure was rendered again.
    /// </summary>
    CallbackCompleted = 64,

    /// <summary>
    /// A fresh stored body was drawn before the fetch returned.
    /// </summary>
    CacheShown = 128,

    /// <summary>
    /// <c>Set</c> ran, or an entry changed and another node reads that key.
    /// </summary>
    LocalLiteral = 256,

    /// <summary>
    /// The component rendered again without one of the reasons above.
    /// </summary>
    Invalidated = 512,
}
