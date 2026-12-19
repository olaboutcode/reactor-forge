namespace ClientApp.Components.Templates;

/// <summary>
/// Define stores line and row. Use places row once for each item.
/// </summary>
internal sealed class RowsExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Define and Use")
            .Path("/templates/rows")
            .Data(TemplateData.Document)
            .Section(true);
    }
}
