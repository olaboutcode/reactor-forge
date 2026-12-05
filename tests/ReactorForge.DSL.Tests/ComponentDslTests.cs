using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.DSL.Tests;

public sealed class ComponentDslTests
{
    [Fact]
    public void Label_and_stack_round_trip_as_json()
    {
        var when = new JsonObject
        {
            ["eq"] = new JsonArray
            {
                new JsonObject
                {
                    ["path"] = "kind",
                },
                "article",
            },
        };
        var stack = ForgeDsl.Component("vStack")
            .With(
                ForgeDsl.Component("label")
                    .Value("title")
                    .Property("textColor", "#FFFFFF")
                    .When(when));

        var json = JsonSerializer.Serialize(stack, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("vStack", restored.Name);
        Assert.Null(restored.Id);
        Assert.Null(restored.Value);
        Assert.Null(restored.Items);
        Assert.Null(restored.When);
        Assert.Null(restored.Properties);
        Assert.Null(restored.State);
        Assert.Empty(restored.Actions);
        Assert.Empty(restored.Motions);
        Assert.DoesNotContain("\"id\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"actions\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"motions\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"state\"", json, StringComparison.Ordinal);

        var label = Assert.Single(restored.Children);
        Assert.Equal("label", label.Name);
        Assert.Equal("title", label.Value?.GetValue<string>());
        Assert.Equal("#FFFFFF", label.Properties?["textColor"]?.GetValue<string>());
        Assert.True(JsonNode.DeepEquals(when, label.When));
        var labelJson = JsonSerializer.Serialize(label, JsonSerializerOptions.Web);
        Assert.DoesNotContain("\"children\"", labelJson, StringComparison.Ordinal);
        Assert.DoesNotContain("\"bindings\"", labelJson, StringComparison.Ordinal);
    }

    [Fact]
    public void Omitted_fields_deserialize_as_empty()
    {
        var restored = JsonSerializer.Deserialize<ComponentNode>(
            """{"name":"page"}""",
            JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("page", restored.Name);
        Assert.Null(restored.Id);
        Assert.Null(restored.Value);
        Assert.Null(restored.Items);
        Assert.Null(restored.When);
        Assert.Null(restored.Properties);
        Assert.Null(restored.State);
        Assert.Empty(restored.Children);
        Assert.Empty(restored.Actions);
        Assert.Empty(restored.Motions);
    }

    [Fact]
    public void Actions_motions_and_state_round_trip()
    {
        const string json = """
            {
              "name": "page",
              "id": "home",
              "items": "prayers",
              "actions": [ { "source": "tap", "popup": "confirm" } ],
              "motions": [ { "name": "fade-in", "target": "title" } ],
              "state": { "count": 0 }
            }
            """;

        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("home", restored.Id);
        Assert.Equal("prayers", restored.Items);
        Assert.Equal("confirm", restored.Actions[0]["popup"]?.GetValue<string>());
        Assert.Equal("title", restored.Motions[0]["target"]?.GetValue<string>());
        Assert.Equal(0, restored.State?["count"]?.GetValue<int>());

        var written = JsonSerializer.Serialize(restored, JsonSerializerOptions.Web);
        var again = JsonSerializer.Deserialize<ComponentNode>(written, JsonSerializerOptions.Web);
        Assert.Equal("confirm", again?.Actions[0]["popup"]?.GetValue<string>());
        Assert.Equal(0, again?.State?["count"]?.GetValue<int>());
    }
}
