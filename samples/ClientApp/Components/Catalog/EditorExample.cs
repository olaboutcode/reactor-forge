namespace ClientApp.Components.Catalog;

/// <summary>
/// The editor text is editor. The editor is 120 tall.
/// </summary>
internal sealed class EditorExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Editor")
            .Path("/catalog/editor");
    }
}
