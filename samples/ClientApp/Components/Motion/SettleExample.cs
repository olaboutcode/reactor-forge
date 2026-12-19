namespace ClientApp.Components.Motion;

/// <summary>
/// Settle springs the translate that is already on the recipe. The spring is snappy. The document defines the player and the buttons.
/// </summary>
internal sealed class SettleExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Settle", "/motion/settle");
}
