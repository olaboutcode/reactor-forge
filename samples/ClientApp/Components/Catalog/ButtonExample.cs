namespace ClientApp.Components.Catalog;

/// <summary>
/// ImageSource is phosphor_plus_circle. The text is Add. ContentLayout puts the image on the left with spacing 8. A tap writes Clicked. The label reads state.pressed.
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
