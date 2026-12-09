using ReactorForge.DSL;
using ReactorForge.Internals;

namespace ReactorForge.Motion;

/// <summary>
/// Plays Reactor.Motion recipes carried on a Reactor.Forge document.
/// Call <see cref="Enable"/> before the first <c>Forge.Parse</c> of a document that carries motions.
/// <c>Forge.Render</c> binds each recipe and plays it forward when its node appears.
/// The page still receives only that visual.
/// </summary>
public static class ForgeMotion
{
    static ForgeMotion() => Install();

    /// <summary>Installs playback so a later <c>Forge.Parse</c> keeps the <c>motions</c> array.</summary>
    public static void Enable() => Install();

    /// <summary>
    /// Reads <paramref name="json"/> the way <c>Forge.Parse</c> does, and keeps the <c>motions</c> array.
    /// An unknown motion call throws <see cref="System.Text.Json.JsonException"/>.
    /// </summary>
    public static ForgeDocument Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        var document = Forge.Parse(json);
        return Playback.Attach(document, json);
    }

    private static void Install()
    {
        MotionHook.Attach = Playback.Attach;
        MotionHook.Push = Playback.Push;
        MotionHook.Chain = Playback.Chain;
        MotionHook.Bind = Playback.Bind;
    }
}
