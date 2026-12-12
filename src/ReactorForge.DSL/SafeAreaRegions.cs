namespace ReactorForge.DSL;

/// <summary>
/// Which safe-area regions an edge obeys. Combine them with <c>|</c>. The document stores the name.
/// </summary>
[Flags]
#pragma warning disable MA0062 // Default mirrors Microsoft.Maui.SafeAreaRegions, which uses -1.
public enum SafeAreaRegions
{
    /// <summary>
    /// No region.
    /// </summary>
    None = 0,

    /// <summary>
    /// The soft input region.
    /// </summary>
    SoftInput = 1,

    /// <summary>
    /// The container region.
    /// </summary>
    Container = 2,

    /// <summary>
    /// Every region.
    /// </summary>
    All = 32768,

    /// <summary>
    /// The platform default.
    /// </summary>
    Default = -1,
}
