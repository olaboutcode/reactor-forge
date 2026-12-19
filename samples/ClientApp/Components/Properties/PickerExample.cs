namespace ClientApp.Components.Properties;

/// <summary>
/// ItemDisplayBinding is the path on each item. The items path is cities. The data document sets cities to Kigali, Paris, and Nairobi. Each item is text, so the path is a dot, and the picker shows that text. The value is Kigali.
/// </summary>
internal sealed class PickerExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Picker")
            .Path("/properties/picker")
            .Data(PropertyData.Document);
    }
}
