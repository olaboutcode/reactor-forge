namespace ClientApp.Components.When;

/// <summary>
/// State switches on kind. One is article, Two is audio, and Three is other.
/// </summary>
internal sealed class RowSwitchExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Row switch")
            .Path("/when/row-switch")
            .Data(WhenData.Document);
    }
}
