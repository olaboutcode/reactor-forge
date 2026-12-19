namespace ClientApp.Components.State;

/// <summary>
/// State stores ready as the boolean false. Set writes Not of that path.
/// </summary>
internal sealed class BooleanExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Boolean")
            .Path("/state/boolean")
            .Section(true);
    }
}
