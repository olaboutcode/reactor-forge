namespace ClientApp.Components.Expressions;

/// <summary>
/// title is two spaces, Hello, and two spaces. toLower, toUpper, trim, length, substring, and replace read that text.
/// </summary>
internal sealed class TextExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Text")
            .Path("/expressions/text")
            .Data(TextData.Document);
    }
}
