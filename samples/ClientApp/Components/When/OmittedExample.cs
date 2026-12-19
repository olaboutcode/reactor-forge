namespace ClientApp.Components.When;

/// <summary>
/// Every child has a when. A row that matches neither when is omitted.
/// </summary>
internal sealed class OmittedExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Omitted")
            .Path("/when/omitted")
            .Data(WhenData.Document);
    }
}
