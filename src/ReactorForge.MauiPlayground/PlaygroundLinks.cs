namespace ReactorForge.MauiPlayground;

/// <summary>
/// Receives a share URL from the platform and keeps it until the page is showing.
/// </summary>
internal static class PlaygroundLinks
{
    private static readonly Lock gate = new();

    private static Uri? pending;

    internal static event EventHandler? Received;

    internal static void Deliver(Uri uri)
    {
        lock (gate)
        {
            pending = uri;
        }

        Received?.Invoke(null, EventArgs.Empty);
    }

    internal static bool TryTake(out Uri uri)
    {
        lock (gate)
        {
            if (pending is not { } held)
            {
                uri = null!;
                return false;
            }

            pending = null;
            uri = held;
            return true;
        }
    }
}
