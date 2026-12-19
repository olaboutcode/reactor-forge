namespace ClientApp.Components.Templates;

/// <summary>
/// Define stores a template. Use places it. Both examples are on this page.
/// </summary>
internal sealed class TemplatesHome : Component
{
    public override VisualNode Render()
    {
        return GroupList.Examples(
            "Templates",
            new RowsExample(),
            new PrimitiveExample());
    }
}
