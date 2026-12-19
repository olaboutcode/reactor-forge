namespace ClientApp.Components.When;

/// <summary>
/// The first when that is true builds the row. A child with no when matches the rows that remain.
/// </summary>
internal sealed class MatchedExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Matched")
            .Path("/when/matched")
            .Data(WhenData.Document);
    }
}
