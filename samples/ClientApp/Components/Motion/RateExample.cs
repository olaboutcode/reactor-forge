namespace ClientApp.Components.Motion;

/// <summary>
/// Both squares travel 140 points. The second sets withRate to 2, so that travel takes half the time. The document defines the player and the buttons.
/// </summary>
internal sealed class RateExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Rate", "/motion/rate");
}
