namespace ClientApp.Components.Catalog;

/// <summary>
/// The label shows the literal label.
/// </summary>
internal sealed class LabelExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Label")
            .Path("/catalog/label");
    }
}
