namespace ReactorForge.Tests;

public sealed class ForgeTests
{
    [Fact]
    public void Parse_reads_a_named_component()
    {
        var component = Forge.Parse("""{"name":"page"}""");

        Assert.Equal("page", component.Name);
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

        var result = Forge.Render(ForgeDsl.Component("page"), components);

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
