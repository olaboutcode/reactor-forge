namespace ReactorForge.Motion;

/// <summary>
/// Motion configuration for an app that registered Reactor.Forge.
/// </summary>
public static class ForgeBuilderExtensions
{
    /// <summary>
    /// Installs playback so a later <c>Forge.Parse</c> keeps the <c>motions</c> array.
    /// An app that skips this call leaves the array unread.
    /// </summary>
    public static ForgeBuilder ConfigureMotion(this ForgeBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ForgeMotion.Install();
        return builder;
    }
}
