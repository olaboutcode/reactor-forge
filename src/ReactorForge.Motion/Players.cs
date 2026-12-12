using ReactorForge.Motion.DSL;
using MotionPlayer = Reactor.Motion.MotionPlayer;
using static Reactor.Motion.MotionPlayerExtensions;

namespace ReactorForge.Motion;

/// <summary>
/// The players bound for the current views, keyed by motion id.
/// </summary>
internal static class Players
{
    private static readonly Lock Gate = new();
    private static readonly Dictionary<string, MotionPlayer> Bound = [with(StringComparer.Ordinal)];

    internal static void Remember(string? id, MotionPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (!string.IsNullOrEmpty(id))
        {
            lock (Gate)
            {
                Bound[id] = player;
            }
        }

        ForgeMotion.Raise(id, player);
    }

    internal static void Invoke(PlayerCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        MotionPlayer? player;
        lock (Gate)
        {
            Bound.TryGetValue(call.Id, out player);
        }

        try
        {
            Run(player, call.Method);
        }
        catch (ObjectDisposedException)
        {
        }
    }

    private static void Run(MotionPlayer? player, string method)
    {
        switch (method)
        {
            case "forward":
                player.Forward();
                break;
            case "reverse":
                player.Reverse();
                break;
            case "pause":
                player?.Pause();
                break;
            case "reset":
                player?.Reset();
                break;
            case "resume":
                player?.Resume();
                break;
            default:
                throw new InvalidOperationException($"Motion has an unknown player call '{method}'.");
        }
    }
}
