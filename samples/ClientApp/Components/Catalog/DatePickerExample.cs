namespace ClientApp.Components.Catalog;

/// <summary>
/// Date is 2026-12-06. The picker is 44 tall.
/// </summary>
internal sealed class DatePickerExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Date picker")
            .Path("/catalog/date-picker");
    }
}
