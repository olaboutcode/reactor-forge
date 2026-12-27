using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Reads one playground entry. The body is the document and the optional data.
/// </summary>
internal static class PlaygroundFetch
{
    internal static async Task<Result> ReadAsync(string shareUrl, CancellationToken cancellation)
    {
        if (!Uri.TryCreate(shareUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
        {
            return Result.Fail("The share URL is an http address.");
        }

        string body;
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            using var response = await client.GetAsync(uri, cancellation).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return Result.Fail("The document was not found.");
            }

            if (!response.IsSuccessStatusCode)
            {
                return Result.Fail("The document could not be loaded.");
            }

            body = await response.Content.ReadAsStringAsync(cancellation).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception error)
        {
            return Result.Fail(error.Message);
        }

        try
        {
            return JsonNode.Parse(body) is not JsonObject entry || entry["document"] is not { } document
                ? Result.Fail("The document is missing.")
                : new Result(document.ToJsonString(), CopyData(entry["data"]), Error: null);
        }
        catch (JsonException)
        {
            return Result.Fail("The text is not JSON.");
        }
    }

    private static JsonNode? CopyData(JsonNode? data) =>
        data is null || data.GetValueKind() == JsonValueKind.Null ? null : data.DeepClone();

    internal static string EventsUrl(string shareUrl)
    {
        var uri = new Uri(shareUrl);
        var path = uri.AbsolutePath.TrimEnd('/');
        if (path.EndsWith("/events", StringComparison.Ordinal))
        {
            path = path[..^"/events".Length];
        }

        return new UriBuilder(uri)
        {
            Path = path + "/events",
            Query = string.Empty,
            Fragment = string.Empty,
        }.Uri.AbsoluteUri;
    }

    /// <summary>
    /// A playground entry, or the reason it could not be read.
    /// </summary>
    internal readonly record struct Result(string? Document, JsonNode? Data, string? Error)
    {
        internal static Result Fail(string error) => new(Document: null, Data: null, error);
    }
}
