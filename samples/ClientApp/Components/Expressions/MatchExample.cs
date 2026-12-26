namespace ClientApp.Components.Expressions;

/// <summary>
/// Keeps titles with and, or, and not. A collection walks each filter. The check is ordinal.
/// </summary>
internal sealed class MatchExample : Component
{
    public override VisualNode Render()
    {
        return new ExampleChrome()
            .Title("Match")
            .Path("/expressions/match")
            .Data(WalkData.Document);
    }
}
