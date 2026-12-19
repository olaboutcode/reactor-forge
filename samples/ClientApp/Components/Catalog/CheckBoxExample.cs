namespace ClientApp.Components.Catalog;

/// <summary>
/// The check box is checked. Color is the primary color.
/// </summary>
internal sealed class CheckBoxExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Check box")
            .Path("/catalog/check-box");
    }
}
