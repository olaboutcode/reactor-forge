namespace ClientApp.Components.Expressions;

/// <summary>
/// Reads the path ready and returns one of two literals. ready is the boolean true, so the result is the literal Yes. The other literal is No.
/// </summary>
internal sealed class IfExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("If")
            .Path("/expressions/if")
            .Data(ExpressionData.Document);
    }
}
