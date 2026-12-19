namespace ClientApp.Components.Expressions;

/// <summary>
/// Formats when, clock, price, ratio, days, and visits in the app's current culture.
/// </summary>
internal sealed class FormatExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Format")
            .Path("/expressions/format")
            .Data(ExpressionData.Document);
    }
}
