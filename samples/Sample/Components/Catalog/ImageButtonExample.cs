namespace Sample.Components.Catalog;

/// <summary>
/// ImageSource is gallery_disc.jpg. Aspect is AspectFit. The button is 88 by 88. A tap writes Clicked. The label reads state.pressed.
/// </summary>
internal sealed class ImageButtonExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Image button")
            .Path("/catalog/image-button");
    }
}
