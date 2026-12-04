using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class ComponentDslTests
{
    [Fact]
    public void Component_round_trips_as_json()
    {
        var component = ForgeDsl.Component("prayer-card")
            .Bind("title", "prayer.title")
            .With(ForgeDsl.Component("label").Bind("text", "prayer.title"));

        var json = JsonSerializer.Serialize(component, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("prayer-card", restored.Name);
        Assert.Equal("prayer.title", restored.Bindings["title"].Expression);

        var label = Assert.Single(restored.Children);
        Assert.Equal("label", label.Name);
        Assert.Equal("prayer.title", label.Bindings["text"].Expression);
    }

    [Fact]
    public void Omitted_bindings_and_children_deserialize_as_empty()
    {
        var restored = JsonSerializer.Deserialize<ComponentNode>(
            """{"name":"page"}""",
            JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("page", restored.Name);
        Assert.Empty(restored.Bindings);
        Assert.Empty(restored.Children);
    }
}
