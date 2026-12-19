namespace ClientApp.Components.Catalog;

/// <summary>
/// ImageSource is gallery_flower.jpg. Aspect is AspectFit. The image is 160 by 160.
/// </summary>
internal sealed class ImageExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Image")
            .Path("/catalog/image");
    }
}
