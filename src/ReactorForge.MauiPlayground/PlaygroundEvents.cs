using System.Text;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Reads <c>changed</c> from a playground event stream.
/// </summary>
internal static class PlaygroundEvents
{
    internal static async Task Listen(string url, Func<Task> onChanged, CancellationToken cancellation)
    {
        using var client = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        using var response = await client
            .GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellation)
            .ConfigureAwait(false);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw new HttpRequestException("The document was not found.");
        }

        response.EnsureSuccessStatusCode();
        var stream = await response.Content.ReadAsStreamAsync(cancellation).ConfigureAwait(false);
        try
        {
            var pending = new StringBuilder();
            var buffer = new byte[512];
            while (true)
            {
                var count = await stream.ReadAsync(buffer, cancellation).ConfigureAwait(false);
                if (count == 0)
                {
                    return;
                }

                pending.Append(Encoding.UTF8.GetString(buffer.AsSpan(0, count)));
                await Dispatch(pending, onChanged).ConfigureAwait(false);
            }
        }
        finally
        {
            await stream.DisposeAsync().ConfigureAwait(false);
        }
    }

    private static async Task Dispatch(StringBuilder pending, Func<Task> onChanged)
    {
        while (true)
        {
            var text = pending.ToString();
            var split = text.IndexOf("\n\n", StringComparison.Ordinal);
            if (split < 0)
            {
                return;
            }

            var frame = text[..split];
            pending.Clear();
            pending.Append(text[(split + 2)..]);
            if (frame.Contains("event: changed", StringComparison.Ordinal))
            {
                await onChanged().ConfigureAwait(false);
            }
        }
    }
}
