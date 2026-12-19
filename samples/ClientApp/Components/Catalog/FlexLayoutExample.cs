namespace ClientApp.Components.Catalog;

/// <summary>
/// Direction is Row, Wrap is Wrap, JustifyContent is SpaceBetween, and AlignItems is Center.
/// </summary>
internal sealed class FlexLayoutExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Flex layout")
            .Path("/catalog/flex-layout");
    }
}
