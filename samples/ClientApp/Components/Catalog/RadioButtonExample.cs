namespace ClientApp.Components.Catalog;

/// <summary>
/// The radio button shows the literal radioButton.
/// </summary>
internal sealed class RadioButtonExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Radio button")
            .Path("/catalog/radio-button");
    }
}
