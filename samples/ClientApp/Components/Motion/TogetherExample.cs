namespace ClientApp.Components.Motion;

/// <summary>
/// And plays the fade and the slide from the bottom in one recipe. The document defines the player and the buttons.
/// </summary>
internal sealed class TogetherExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Together", "/motion/together");
}
