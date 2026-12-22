namespace ClientApp.Components.When;

/// <summary>
/// The article and audio cases match those rows. The default builds the row that remains.
/// </summary>
internal sealed class DefaultExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Default")
            .Path("/when/default")
            .Data(WhenData.Document);
    }
}
