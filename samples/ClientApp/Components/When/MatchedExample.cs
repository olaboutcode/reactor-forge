namespace ClientApp.Components.When;

/// <summary>
/// The first case that is true builds the row. The default matches the rows that remain.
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
