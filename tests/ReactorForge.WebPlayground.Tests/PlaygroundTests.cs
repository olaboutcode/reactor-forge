using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace ReactorForge.WebPlayground.Tests;

public sealed class PlaygroundTests : IClassFixture<WebApplicationFactory<PlaygroundEntry>>
{
    private readonly WebApplicationFactory<PlaygroundEntry> factory;

    public PlaygroundTests(WebApplicationFactory<PlaygroundEntry> factory) => this.factory = factory;

    [Fact]
    public async Task Post_returns_an_id_and_the_share_url()
    {
        var created = await Post("""{"document":{"version":"one"}}""");

        Assert.Equal(12, created.Id.Length);
        Assert.StartsWith("http", created.Url, StringComparison.Ordinal);
        Assert.EndsWith($"/playground/{created.Id}", created.Url, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_returns_the_document_and_the_data()
    {
        var client = factory.CreateClient();
        var created = await Post(client, """{"document":{"version":"one"},"data":{"title":"Hello"}}""");

        var response = await client.GetAsync(new Uri($"/playground/{created.Id}", UriKind.Relative));
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(JsonNode.DeepEquals(body?["document"], JsonNode.Parse("""{"version":"one"}""")));
        Assert.True(JsonNode.DeepEquals(body?["data"], JsonNode.Parse("""{"title":"Hello"}""")));
    }

    [Fact]
    public async Task Get_omits_data_when_none_was_stored()
    {
        var client = factory.CreateClient();
        var created = await Post(client, """{"document":{"version":"one"}}""");

        var response = await client.GetAsync(new Uri($"/playground/{created.Id}", UriKind.Relative));
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync()) as JsonObject;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(body);
        Assert.True(JsonNode.DeepEquals(body["document"], JsonNode.Parse("""{"version":"one"}""")));
        Assert.False(body.ContainsKey("data"));
    }

    [Fact]
    public async Task Put_replaces_the_document_and_drops_omitted_data()
    {
        var client = factory.CreateClient();
        var created = await Post(client, """{"document":{"version":"one"},"data":{"title":"Hello"}}""");

        var put = await client.PutAsync(
            new Uri($"/playground/{created.Id}", UriKind.Relative),
            Json("""{"document":{"version":"two"}}"""));
        var response = await client.GetAsync(new Uri($"/playground/{created.Id}", UriKind.Relative));
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync()) as JsonObject;

        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);
        Assert.NotNull(body);
        Assert.True(JsonNode.DeepEquals(body["document"], JsonNode.Parse("""{"version":"two"}""")));
        Assert.False(body.ContainsKey("data"));
    }

    [Fact]
    public async Task Unknown_id_is_not_found()
    {
        var client = factory.CreateClient();

        var document = await client.GetAsync(new Uri("/playground/missing-id", UriKind.Relative));
        var replace = await client.PutAsync(
            new Uri("/playground/missing-id", UriKind.Relative),
            Json("""{"document":{"version":"one"}}"""));
        var events = await client.GetAsync(new Uri("/playground/missing-id/events", UriKind.Relative));
        var qr = await client.GetAsync(new Uri("/playground/missing-id/qr", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, document.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, replace.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, events.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, qr.StatusCode);
    }

    [Fact]
    public async Task Compile_returns_the_document_and_stores_nothing()
    {
        var store = factory.Services.GetRequiredService<PlaygroundStore>();
        var before = store.Count;
        var client = factory.CreateClient();

        var response = await client.PostAsync(
            new Uri("/playground/compile", UriKind.Relative),
            Text(ValidSnippet));
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("label", body?["pages"]?["home"]?["name"]?.GetValue<string>());
        Assert.Equal("Hello", body?["pages"]?["home"]?["value"]?["lit"]?.GetValue<string>());
        Assert.Equal(before, store.Count);
    }

    [Fact]
    public async Task Compile_returns_the_message_and_stores_nothing()
    {
        var store = factory.Services.GetRequiredService<PlaygroundStore>();
        var before = store.Count;
        var client = factory.CreateClient();

        var response = await client.PostAsync(
            new Uri("/playground/compile", UriKind.Relative),
            Text("ForgeDsl.Missing();"));
        var message = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Missing", message, StringComparison.Ordinal);
        Assert.Equal(before, store.Count);
    }

    [Fact]
    public async Task Compile_rejects_a_snippet_that_returns_nothing()
    {
        var store = factory.Services.GetRequiredService<PlaygroundStore>();
        var before = store.Count;
        var client = factory.CreateClient();

        var response = await client.PostAsync(
            new Uri("/playground/compile", UriKind.Relative),
            Text("null"));
        var message = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("The snippet did not return a document.", message);
        Assert.Equal(before, store.Count);
    }

    [Fact]
    public async Task Check_accepts_a_valid_document()
    {
        var store = factory.Services.GetRequiredService<PlaygroundStore>();
        var before = store.Count;
        var client = factory.CreateClient();

        var response = await client.PostAsync(
            new Uri("/playground/check", UriKind.Relative),
            Json(ValidDocument));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(before, store.Count);
    }

    [Fact]
    public async Task Check_returns_the_message_and_stores_nothing()
    {
        var store = factory.Services.GetRequiredService<PlaygroundStore>();
        var before = store.Count;
        var client = factory.CreateClient();

        var response = await client.PostAsync(
            new Uri("/playground/check", UriKind.Relative),
            Json("""{"version":"one"}"""));
        var message = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("A Reactor.Forge document needs a page.", message, StringComparison.Ordinal);
        Assert.Equal(before, store.Count);
    }

    [Fact]
    public async Task Qr_draws_the_share_url()
    {
        var client = factory.CreateClient();
        var created = await Post(client, """{"document":{"version":"one"}}""");

        var response = await client.GetAsync(new Uri($"/playground/{created.Id}/qr", UriKind.Relative));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/svg+xml", response.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("<svg", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Put_pushes_changed()
    {
        await using var app = PlaygroundHost.Create([], "http://127.0.0.1:0");
        await app.StartAsync();
        using var client = new HttpClient
        {
            BaseAddress = new Uri(app.Urls.Single()),
            Timeout = TimeSpan.FromSeconds(8),
        };
        var created = await Post(client, """{"document":{"version":"one"}}""");
        using var events = await client.GetAsync(
            new Uri($"/playground/{created.Id}/events", UriKind.Relative),
            HttpCompletionOption.ResponseHeadersRead);
        Assert.Equal("text/event-stream", events.Content.Headers.ContentType?.MediaType);

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var reading = ReadEvent(events, timeout.Token);
        var put = await client.PutAsync(
            new Uri($"/playground/{created.Id}", UriKind.Relative),
            Json("""{"document":{"version":"two"}}"""));
        var text = await reading;

        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);
        Assert.Contains("event: changed", text, StringComparison.Ordinal);
        Assert.Contains("data: {}", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_without_a_document_is_rejected()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsync(
            new Uri("/playground", UriKind.Relative),
            Json("""{"data":{"title":"Hello"}}"""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<Created> Post(string json)
    {
        var client = factory.CreateClient();
        return await Post(client, json).ConfigureAwait(false);
    }

    private static async Task<Created> Post(HttpClient client, string json)
    {
        var response = await client.PostAsync(new Uri("/playground", UriKind.Relative), Json(json)).ConfigureAwait(false);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return new Created(body!["id"]!.GetValue<string>(), body["url"]!.GetValue<string>());
    }

    private static async Task<string> ReadEvent(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var buffer = new byte[128];
        var builder = new StringBuilder();
        while (!builder.ToString().Contains("changed", StringComparison.Ordinal))
        {
            var count = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
            if (count == 0)
            {
                break;
            }

            builder.Append(Encoding.UTF8.GetString(buffer, 0, count));
        }

        return builder.ToString();
    }

    private const string ValidSnippet = """
        ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Lit("Hello")));
        """;

    private const string ValidDocument = """
        {
          "version": "playground",
          "pages": {
            "home": {
              "name": "label",
              "value": { "lit": "Hello" }
            }
          }
        }
        """;

    private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

    private static StringContent Text(string text) => new(text, Encoding.UTF8, "text/plain");

    private sealed record Created(string Id, string Url);
}
