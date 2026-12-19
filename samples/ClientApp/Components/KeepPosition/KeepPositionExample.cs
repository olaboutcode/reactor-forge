namespace ClientApp.Components.KeepPosition;

/// <summary>
/// The stored page is shown at once. The next document waits, then the caption switches. list, name, and pages keep their ids.
/// </summary>
internal sealed class KeepPositionExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("KeepPosition")
            .Path("/keep-position")
            .Data(KeepPositionData.Document);
    }
}
