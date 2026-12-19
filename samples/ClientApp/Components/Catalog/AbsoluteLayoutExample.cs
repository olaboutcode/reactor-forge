namespace ClientApp.Components.Catalog;

/// <summary>
/// Three boxes sit on the layout by TranslationX and TranslationY. The layout is 180 tall.
/// </summary>
internal sealed class AbsoluteLayoutExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Absolute layout")
            .Path("/catalog/absolute-layout");
    }
}
