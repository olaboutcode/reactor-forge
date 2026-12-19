using System.Text.Json;
using Style = ReactorForge.Internals.Style;

namespace ReactorForge.Tests;

public sealed class ColorsTests
{
    public ColorsTests() => Forge.ClearDocuments();

    [Fact]
    public void Parse_packs_a_named_color()
    {
        var document = Forge.Parse("""
            {
              "version": "colors",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": { "textColor": "White" }
                }
              }
            }
            """);

        var style = Style.For(document.Pages["home"]);
        Assert.Equal(Microsoft.Maui.Graphics.Colors.White, style.Colors[0]);
    }

    [Theory]
    [InlineData("#1C1")]
    [InlineData("#F1C1")]
    [InlineData("#1C1C1E")]
    [InlineData("#FF1C1C1E")]
    [InlineData("rgb(28, 28, 30)")]
    [InlineData("rgb(11%, 11%, 12%)")]
    [InlineData("rgba(28, 28, 30, 0.5)")]
    [InlineData("rgba(100%, 0%, 0%, 0.8)")]
    [InlineData("hsl(120, 100%, 50%)")]
    [InlineData("hsla(120, 100%, 50%, .8)")]
    [InlineData("hsv(120, 100%, 50%)")]
    [InlineData("hsva(120, 100%, 50%, .8)")]
    public void Parse_packs_a_color_format(string text)
    {
        var document = Forge.Parse(
            "{\"version\":" + JsonSerializer.Serialize("format-" + text)
            + ",\"pages\":{\"home\":{\"name\":\"label\",\"properties\":{\"textColor\":"
            + JsonSerializer.Serialize(text) + "}}}}");

        var style = Style.For(document.Pages["home"]);
        Assert.Equal(Color.Parse(text), style.Colors[0]);
    }

    [Theory]
    [InlineData("#xyzxyz")]
    [InlineData("rgb(255, 0)")]
    [InlineData("cmyk(0, 0, 0, 0)")]
    public void Parse_rejects_a_color_format(string text)
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse(
            "{\"version\":" + JsonSerializer.Serialize("reject-" + text)
            + ",\"pages\":{\"home\":{\"name\":\"label\",\"properties\":{\"textColor\":"
            + JsonSerializer.Serialize(text) + "}}}}"));

        Assert.Contains(text, error.Message, StringComparison.Ordinal);
        Assert.Contains("color", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_an_unknown_color_name()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""
            {
              "version": "colors-unknown",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": { "textColor": "NotAColor" }
                }
              }
            }
            """));

        Assert.Contains("NotAColor", error.Message, StringComparison.Ordinal);
        Assert.Contains("color", error.Message, StringComparison.Ordinal);
    }
}
