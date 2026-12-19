namespace ClientApp.Components.Catalog;

/// <summary>
/// Time is 09:30:00. The picker is 44 tall.
/// </summary>
internal sealed class TimePickerExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Time picker")
            .Path("/catalog/time-picker");
    }
}
