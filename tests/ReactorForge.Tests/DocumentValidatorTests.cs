using System.Net;
using System.Text.Json.Nodes;

namespace ReactorForge.Tests;

public sealed class DocumentValidatorTests
{
    private const string Url = "http://localhost/forge";

    public DocumentValidatorTests() => Forge.ClearDocuments();

    [Fact]
    public void Render_without_a_hook_still_draws()
    {
        var phase = new ForgeService(new HttpClient()).Render(Document("89-none", "One"), Data());

        Assert.True(phase is ForgeLoaded);
    }

    [Fact]
    public void An_accepting_hook_receives_the_json_and_the_document()
    {
        var json = Document("89-accept", "One");
        string? seen = null;
        ForgeDocument? document = null;
        var service = Service((body, parsed, _) =>
        {
            seen = body;
            document = parsed;
            return true;
        });

        var phase = service.Render(json, Data());

        Assert.True(phase is ForgeLoaded);
        Assert.Equal(json, seen);
        Assert.Equal("89-accept", document?.Version);
    }

    [Fact]
    public void A_rejecting_hook_fails_and_draws_nothing()
    {
        var service = Service((_, _, _) => false);

        var phase = service.Render(Document("89-reject", "One"), Data());

        Assert.Equal("The document was rejected.", Message(phase));
    }

    [Fact]
    public async Task An_async_hook_is_awaited()
    {
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var service = new ForgeService(new HttpClient(), (_, _, _) => new ValueTask<bool>(gate.Task));
        var pending = service.Render(Document("89-async", "One"), _ => Task.FromResult<JsonNode?>(Data()));
        await Task.Yield();

        Assert.False(pending.IsCompleted);

        gate.SetResult(true);
        Assert.True(await pending is ForgeLoaded);
    }

    [Fact]
    public async Task A_cancelled_token_throws()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var service = Service((_, _, token) =>
        {
            token.ThrowIfCancellationRequested();
            return true;
        });

        var pending = service.Render(
            Document("89-cancel", "One"),
            _ => Task.FromResult<JsonNode?>(Data()),
            cancellation: cancellation.Token);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
    }

    [Fact]
    public async Task A_rejected_response_is_not_stored()
    {
        var store = new DictionaryCacheStore();
        var handler = new BodyHandler(Document("89-store", "Fetched"));
        var service = new ForgeService(
            new HttpClient(handler),
            store,
            ForgeCachePolicy.NetworkFirst(),
            string.Empty,
            TimeProvider.System,
            (_, _, _) => new ValueTask<bool>(false));

        var phase = await service.Load(Url);

        Assert.Equal("The document was rejected.", Message(phase));
        Assert.Equal(0, store.Writes);
        Assert.False(store.Contains(string.Empty, Url));
    }

    [Fact]
    public async Task A_stored_body_is_checked_again_before_it_is_drawn()
    {
        var json = Document("89-stored", "Stored");
        var store = await Seed(json);
        string? seen = null;
        var service = new ForgeService(
            new HttpClient(new BodyHandler("{}")),
            store,
            ForgeCachePolicy.CacheOnly(),
            string.Empty,
            TimeProvider.System,
            (body, _, _) =>
            {
                seen = body;
                return new ValueTask<bool>(false);
            });

        var phase = await service.Load(Url);

        Assert.Equal(json, seen);
        Assert.Equal("The document was rejected.", Message(phase));
    }

    [Fact]
    public void An_exception_from_the_hook_fails_the_render()
    {
        var service = Service((_, _, _) => throw new InvalidOperationException("missing seal"));

        var phase = service.Render(Document("89-throw", "One"), Data());

        Assert.Equal("missing seal", Message(phase));
    }

    private static string Message(ForgePhase phase) =>
        phase is Failed failed ? failed.Message : throw new InvalidOperationException("Expected a failed phase.");

    private static async Task<DictionaryCacheStore> Seed(string json)
    {
        var store = new DictionaryCacheStore();
        await store.WriteAsync(string.Empty, Url, json, DateTimeOffset.UnixEpoch).ConfigureAwait(false);
        return store;
    }

    private static ForgeService Service(Func<string, ForgeDocument, CancellationToken, bool> validate) =>
        new(new HttpClient(), (json, document, cancellation) => new ValueTask<bool>(validate(json, document, cancellation)));

    private static string Document(string version, string title) => $$"""
        {
          "version": "{{version}}",
          "pages": {
            "home": { "name": "label", "value": { "lit": "{{title}}" } }
          }
        }
        """;

    private static JsonNode Data() =>
        JsonNode.Parse("{}") ?? throw new InvalidOperationException("Expected a JSON document.");

    private sealed class BodyHandler(string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body),
            });
        }
    }
}
