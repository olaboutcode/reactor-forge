namespace Sample.Components.Catalog;

/// <summary>
/// ImageSource is phosphor_plus_circle. The text is Add. ContentLayout puts the image on top with spacing 8.
/// </summary>
internal sealed class ButtonExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Button")
            .Path("/catalog/button");
    }
}
