using System.Text.Json;

namespace ReactorForge.Tests;

public sealed class ComponentDslTests
{
    [Fact]
    public void Component_round_trips_as_json()
    {
        var component = Forge.Component("page", Forge.Component("label"));

        var json = JsonSerializer.Serialize(component, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<Component>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("page", restored.Type);
        Assert.Equal("label", Assert.Single(restored.Children).Type);
    }

    [Fact]
    public void Omitted_children_deserialize_as_empty()
    {
        var restored = JsonSerializer.Deserialize<Component>(
            """{"type":"page"}""",
            JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal("page", restored.Type);
        Assert.Empty(restored.Children);
    }
}
