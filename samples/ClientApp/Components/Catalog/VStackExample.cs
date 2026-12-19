namespace ClientApp.Components.Catalog;

/// <summary>
/// Spacing puts each child on its own row. SafeAreaEdges is Container.
/// </summary>
internal sealed class VStackExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Vertical stack")
            .Path("/catalog/v-stack");
    }
}
