namespace ClientApp.Components.Templates;

/// <summary>
/// A template named label is stored and not used, because label is a registered primitive.
/// </summary>
internal sealed class PrimitiveExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("A registered name")
            .Path("/templates/primitive")
            .Data(TemplateData.Document)
            .Section(true);
    }
}
