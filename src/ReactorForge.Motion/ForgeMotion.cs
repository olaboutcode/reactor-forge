using ReactorForge.Internals;
using MotionPlayer = Reactor.Motion.MotionPlayer;

namespace ReactorForge.Motion;

/// <summary>
/// Binds Reactor.Motion recipes carried on a Reactor.Forge document.
/// An app installs playback with <see cref="ForgeBuilderExtensions.ConfigureMotion"/> on <c>UseReactorForge</c>.
/// <c>Forge.Render</c> binds each recipe with <c>BindMotion</c> and does not start it.
/// A reused child still satisfies a parent target.
/// Keep the <see cref="MotionPlayer"/> from <see cref="OnBind"/>, or put <c>Forward</c>, <c>Reverse</c>, <c>Pause</c>, <c>Reset</c>, or <c>Resume</c> on a button.
/// The page still receives only that visual.
/// </summary>
public static class ForgeMotion
{
    private static Action<string?, MotionPlayer>? _onBind;

    /// <summary>
    /// Receives each <see cref="MotionPlayer"/> when its view loads.
    /// The first argument is the motion id, or null when the recipe has none. Playback has not started.
    /// Pass null to clear the handler. A later call replaces the earlier one.
    /// </summary>
    public static void OnBind(Action<string?, MotionPlayer>? onBind) => _onBind = onBind;

    internal static void Raise(string? id, MotionPlayer player) => _onBind?.Invoke(id, player);

    /// <summary>
    /// Installs playback so a later <c>Forge.Parse</c> keeps the <c>motions</c> array.
    /// </summary>
    internal static void Install()
    {
        MotionHook.Attach = Playback.Attach;
        MotionHook.Push = Playback.Push;
        MotionHook.Chain = Playback.Chain;
        MotionHook.Bind = Playback.Bind;
        MotionHook.Seen = Playback.Seen;
    }
}
