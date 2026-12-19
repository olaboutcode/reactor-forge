namespace ClientApp.Components.Motion;

/// <summary>
/// WithSpring uses the gentle spring. The square moves 120 points on X. The document defines the player and the buttons.
/// </summary>
internal sealed class SpringExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Gentle spring", "/motion/spring");
}
