namespace ClientApp.Components.Layout;

/// <summary>
/// absoluteLayoutFlags and absoluteLayoutBounds are literals on each box.
/// </summary>
internal sealed class FlagsExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Absolute flags")
            .Path("/layout/flags");
    }
}
