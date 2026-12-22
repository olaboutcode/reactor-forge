using System.Text.Json;

namespace ReactorForge.DSL.Tests;

public sealed class TokenTests
{
    [Fact]
    public void Token_round_trips()
    {
        var label = ForgeDsl.Label(ForgeDsl.Path("title"))
            .TextColor(ForgeDsl.Token("color.ink"))
            .FontSize(ForgeDsl.Token("type.body"));

        var json = JsonSerializer.Serialize(label, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<ComponentNode>(json, JsonSerializerOptions.Web);

        Assert.Contains("""{"token":"color.ink"}""", json, StringComparison.Ordinal);
        Assert.Contains("""{"token":"type.body"}""", json, StringComparison.Ordinal);
        Assert.NotNull(restored);
        Assert.True(restored.Properties?["textColor"] is Expr color && color is Token { Name: "color.ink" });
        Assert.True(restored.Properties?["fontSize"] is Expr size && size is Token { Name: "type.body" });
    }

    [Fact]
    public void Token_rejects_an_empty_name()
    {
        Assert.Throws<ArgumentException>(() => ForgeDsl.Token(""));
        var read = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ForgeDocument>(
            """{"version":"1","pages":{"home":{"name":"label","properties":{"textColor":{"token":""}}}}}""",
            JsonSerializerOptions.Web));
        Assert.Contains("pages.home.properties.textColor: Expected a non-empty string.", read.Message, StringComparison.Ordinal);
    }
}
