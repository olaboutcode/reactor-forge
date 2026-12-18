using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class IntentTests
{
    [Fact]
    public void Intent_round_trips_with_a_value()
    {
        var button = ForgeDsl.Button(ForgeDsl.Lit("Share"))
            .On("tap", ForgeDsl.Intent("share", ForgeDsl.Path("url")));

        var json = JsonSerializer.Serialize(button, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains(
            """{"source":"tap","action":"intent","intent":{"name":"share","value":{"path":"url"}}}""",
            json,
            StringComparison.Ordinal);
        var action = Assert.Single(restored!.Actions);
        Assert.Equal("tap", action.Source);
        Assert.True(action.Command is Intent { Name: "share", Value: Path { Key: "url" } });
    }

    [Fact]
    public void Intent_round_trips_without_a_value()
    {
        var button = ForgeDsl.Button(ForgeDsl.Lit("Copy")).On("tap", ForgeDsl.Intent("copy"));

        var json = JsonSerializer.Serialize(button, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains(
            """{"source":"tap","action":"intent","intent":{"name":"copy"}}""",
            json,
            StringComparison.Ordinal);
        var action = Assert.Single(restored!.Actions);
        Assert.True(action.Command is Intent { Name: "copy", Value: null });
    }

    [Fact]
    public void Intent_rejects_an_empty_name()
    {
        Assert.Throws<ArgumentException>(() => ForgeDsl.Intent(""));
        var read = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ForgeDocument>(
            """{"version":"1","pages":{"home":{"name":"button","actions":[{"action":"intent","intent":{"name":""}}]}}}""",
            JsonSerializerOptions.Web));
        Assert.Contains("pages.home.actions[0]: Expected a non-empty string.", read.Message, StringComparison.Ordinal);
    }
}
