using System.Reflection;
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

    [Fact]
    public void Named_colors_match_the_graphics_catalog()
    {
        var expected = Names(typeof(Microsoft.Maui.Graphics.Colors), typeof(Microsoft.Maui.Graphics.Color));
        var actual = typeof(ReactorForge.DSL.Colors)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .OrderBy(field => field.Name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected, actual.Select(field => field.Name), StringComparer.Ordinal);
        foreach (var field in actual)
        {
            Assert.Equal(field.Name, field.GetRawConstantValue());
        }
    }

    private static string[] Names(Type type, Type color)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
        var names = new List<string>();
        foreach (var field in type.GetFields(flags))
        {
            if (field.FieldType == color && !Obsolete(field) && Ident(field.Name))
            {
                names.Add(field.Name);
            }
        }

        foreach (var property in type.GetProperties(flags))
        {
            if (property.GetMethod is { IsPublic: true, IsStatic: true }
                && property.PropertyType == color
                && !Obsolete(property)
                && Ident(property.Name))
            {
                names.Add(property.Name);
            }
        }

        return [.. names.OrderBy(name => name, StringComparer.Ordinal)];
    }

    private static bool Obsolete(MemberInfo member)
    {
        return member.GetCustomAttributesData().Any(attribute =>
            string.Equals(attribute.AttributeType.Name, "ObsoleteAttribute", StringComparison.Ordinal));
    }

    private static bool Ident(string name)
    {
        return name.Length > 0
            && (char.IsLetter(name[0]) || name[0] == '_')
            && name.All(character => char.IsLetterOrDigit(character) || character == '_');
    }
}
