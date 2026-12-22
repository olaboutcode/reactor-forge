using System.Collections;
using System.Reflection;
using System.Text.Json.Nodes;

namespace ReactorForge.Tests;

public sealed class CustomPropertyTests : IDisposable
{
    public CustomPropertyTests()
    {
        Forge.ClearDocuments();
        Forge.ClearComponents();
    }

    public void Dispose() => Forge.ClearComponents();

    [Fact]
    public void Parse_rejects_a_generated_name()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse(
            """
            {
              "version": "custom-generated",
              "pages": { "home": { "name": "label", "custom": { "fontSize": 22 } } }
            }
            """));

        Assert.Contains(
            "pages.home.custom.fontSize: 'fontSize' is a generated property on 'label'.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_a_name_that_is_not_camel_case()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse(
            """
            {
              "version": "custom-case",
              "pages": { "home": { "name": "label", "custom": { "font_size": "New" } } }
            }
            """));

        Assert.Contains(
            "pages.home.custom.font_size: 'font_size' is not camelCase.",
            error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Render_passes_custom_properties_to_a_replaced_catalog_name()
    {
        Forge.ClearComponents();
        IReadOnlyDictionary<string, JsonNode?>? seen = null;
        Forge.Component("label", (_, _, properties) =>
        {
            seen = properties;
            return new MauiReactor.Label();
        });
        var document = Forge.Parse(
            """
            {
              "version": "custom-label",
              "pages": {
                "home": {
                  "name": "label",
                  "properties": { "fontSize": 22 },
                  "custom": { "caption": { "path": "item.caption" } }
                }
              }
            }
            """);

        var label = Assert.IsType<MauiReactor.Label>(Forge.Render(
            document,
            "home",
            JsonNode.Parse("""{ "item": { "caption": "New" } }""")!));

        Assert.Equal("New", seen?["caption"]?.GetValue<string>());
        Assert.False(seen!.ContainsKey("fontSize"));
        Assert.Equal(22d, Assigned(label, Microsoft.Maui.Controls.Label.FontSizeProperty));
    }

    [Fact]
    public void Render_merges_custom_properties_into_a_component_map()
    {
        Forge.ClearComponents();
        IReadOnlyDictionary<string, JsonNode?>? seen = null;
        Forge.Component("badge", (_, _, properties) =>
        {
            seen = properties;
            return new MauiReactor.Label();
        });
        var document = Forge.Parse(
            """
            {
              "version": "custom-badge",
              "pages": {
                "home": {
                  "name": "badge",
                  "properties": { "note": "Pinned" },
                  "custom": { "caption": "New" }
                }
              }
            }
            """);

        Forge.Render(document, "home", JsonNode.Parse("{}")!);

        Assert.Equal("Pinned", seen?["note"]?.GetValue<string>());
        Assert.Equal("New", seen?["caption"]?.GetValue<string>());
    }

    private static object? Assigned(VisualNode node, BindableProperty property)
    {
        var bag = Bag(node);
        return bag.Contains(property) ? bag[property] : null;
    }

    private static IDictionary Bag(VisualNode node)
    {
        var field = typeof(VisualNode).GetField("_propertiesToSet", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(node) as IDictionary
            ?? throw new InvalidOperationException("MauiReactor did not keep the property bag.");
    }
}
