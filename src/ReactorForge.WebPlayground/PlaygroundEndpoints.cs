using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;
using Microsoft.AspNetCore.Http.Features;

namespace ReactorForge.WebPlayground;

/// <summary>
/// Creates, reads, and replaces a playground document, and streams a change event.
/// </summary>
internal static class PlaygroundEndpoints
{
    private static readonly byte[] Changed = "event: changed\ndata: {}\n\n"u8.ToArray();

    internal static void Map(WebApplication app)
    {
        app.MapPost("/playground", Create);
        app.MapGet("/playground/{id}", Read);
        app.MapPut("/playground/{id}", Replace);
        app.MapGet("/playground/{id}/events", Events);
    }

    private static async Task<IResult> Create(HttpRequest request, PlaygroundStore store)
    {
        var body = await ReadBody(request).ConfigureAwait(false);
        if (body is null)
        {
            return Results.BadRequest();
        }

        var id = store.Add(body.Value.Document, body.Value.Data);
        var url = ShareUrl(request, id);
        return Results.Created(url, new Created(id, url));
    }

    private static IResult Read(string id, PlaygroundStore store) =>
        store.TryGet(id, out var payload) && payload is not null
            ? Results.Json(payload)
            : Results.NotFound();

    private static async Task<IResult> Replace(string id, HttpRequest request, PlaygroundStore store)
    {
        var body = await ReadBody(request).ConfigureAwait(false);
        return body is null
            ? Results.BadRequest()
            : store.Replace(id, body.Value.Document, body.Value.Data)
                ? Results.NoContent()
                : Results.NotFound();
    }

    private static async Task Events(
        HttpContext context,
        string id,
        PlaygroundStore store,
        CancellationToken cancellationToken)
    {
        var subscription = store.Listen(id);
        if (subscription is null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        using (subscription)
        {
            context.Features.Get<IHttpResponseBodyFeature>()?.DisableBuffering();
            context.Response.ContentType = "text/event-stream";
            context.Response.Headers.CacheControl = "no-cache";
            await context.Response.StartAsync(cancellationToken).ConfigureAwait(false);
            await context.Response.BodyWriter.FlushAsync(cancellationToken).ConfigureAwait(false);
            await WriteChanges(context.Response, subscription.Reader, cancellationToken).ConfigureAwait(false);
        }
    }

    private static async Task WriteChanges(
        HttpResponse response,
        ChannelReader<bool> reader,
        CancellationToken cancellationToken)
    {
        while (await reader.WaitToReadAsync(cancellationToken).ConfigureAwait(false))
        {
            while (reader.TryRead(out _))
            {
                await response.BodyWriter.WriteAsync(Changed, cancellationToken).ConfigureAwait(false);
                await response.BodyWriter.FlushAsync(cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static async Task<PlaygroundBody?> ReadBody(HttpRequest request)
    {
        JsonNode? body;
        try
        {
            body = await JsonNode.ParseAsync(request.Body).ConfigureAwait(false);
        }
        catch (JsonException)
        {
            return null;
        }

        if (body is not JsonObject obj || obj["document"] is not { } document)
        {
            return null;
        }

        var data = obj["data"];
        return new PlaygroundBody(document, data);
    }

    private static string ShareUrl(HttpRequest request, string id) =>
        $"{request.Scheme}://{request.Host}{request.PathBase}/playground/{id}";

    private readonly record struct PlaygroundBody(JsonNode Document, JsonNode? Data);

    private sealed record Created(string Id, string Url);
}
