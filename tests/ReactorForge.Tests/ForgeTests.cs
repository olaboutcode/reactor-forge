using System.Text.Json;

namespace ReactorForge.Tests;

public sealed class ForgeTests
{
    [Fact]
    public void Parse_reads_a_document()
    {
        var document = Forge.Parse("""
            {
              "version": "2026-12-04.1",
              "screens": { "home": { "name": "page" } }
            }
            """);

        Assert.Equal("2026-12-04.1", document.Version);
        Assert.Empty(document.Components);
        Assert.Equal("page", document.Screens["home"].Name);
    }

    [Fact]
    public void Parse_rejects_a_document_without_a_version()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""{"screens":{}}"""));

        Assert.Contains("version", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_an_unnamed_document_entry()
    {
        var error = Assert.Throws<FormatException>(() => Forge.Parse("""
            { "version": "1", "screens": { "home": {} } }
            """));

        Assert.Contains("named", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_a_document_that_is_not_an_object()
    {
        var error = Assert.Throws<JsonException>(() => Forge.Parse("[]"));

        Assert.Contains("JSON object", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_splits_a_key_path_into_segments()
    {
        var document = Forge.Parse("""
            {
              "version": "1",
              "screens": {
                "home": {
                  "name": "collectionView",
                  "items": "prayers",
                  "children": [ { "name": "label", "value": "author.city" } ]
                }
              }
            }
            """);

        var home = document.Screens["home"];
        Assert.Equal("prayers", home.Items?.Key);
        Assert.Equal("prayers", home.Items?.Segments[0]);
        Assert.Equal(1, home.Items?.Segments.Length);
        var label = Assert.Single(home.Children);
        if (label.Value is not ReactorForge.DSL.Path value)
        {
            throw new InvalidOperationException("Expected a path.");
        }

        Assert.Equal("author.city", value.Key);
        Assert.Equal("author", value.Segments[0]);
        Assert.Equal("city", value.Segments[1]);
        Assert.Equal(2, value.Segments.Length);
    }

    [Fact]
    public void Render_invokes_the_factory_for_the_component_name()
    {
        VisualNode? rendered = null;
        var components = new Dictionary<string, Func<ComponentNode, IReadOnlyList<VisualNode>, VisualNode>>(
            StringComparer.Ordinal)
        {
            ["page"] = (component, children) =>
            {
                rendered = new ProbeNode(component.Name, children.Count);
                return rendered;
            },
        };

        var result = Forge.Render(ForgeDsl.Page(), components);

        Assert.Same(rendered, result);
        var probe = Assert.IsType<ProbeNode>(result);
        Assert.Equal("page", probe.ComponentName);
        Assert.Equal(0, probe.ChildCount);
    }

    sealed class ProbeNode(string componentName, int childCount) : VisualNode
    {
        public string ComponentName { get; } = componentName;

        public int ChildCount { get; } = childCount;
    }
}
