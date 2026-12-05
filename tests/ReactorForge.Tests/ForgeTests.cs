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
