namespace ReactorForge.Internals;

/// <summary>
/// The optional debug callback. It stays null until <c>ConfigureDebug</c> sets it.
/// A null callback returns before the event is built.
/// </summary>
internal static class DebugHook
{
    internal static Action<ForgeDebugEvent>? Handler { get; set; }

    internal static void Report(
        ForgeDebugKind kind,
        ForgeRenderReason? reason = null,
        string? path = null,
        string? message = null,
        Exception? error = null,
        ForgePlace? place = null,
        ForgeClearReason? cleared = null)
    {
        var handler = Handler;
        if (handler is null)
        {
            return;
        }

        handler(new ForgeDebugEvent(kind, reason, path, message, error, place, cleared));
    }
}
