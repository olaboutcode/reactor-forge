namespace ClientApp.Components.Helpers;

/// <summary>
/// Expandable toggles state.open. The page starts closed.
/// </summary>
internal sealed class ExpandableExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Expandable")
            .Path("/helpers/expandable")
            .Section(true);
    }
}
