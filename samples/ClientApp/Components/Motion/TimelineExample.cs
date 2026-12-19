namespace ClientApp.Components.Motion;

/// <summary>
/// The timeline default is 700 milliseconds and cubicOut, and it waits 200 milliseconds. Add places the fade and the slide. Then places the scale. The document defines the player and the buttons.
/// </summary>
internal sealed class TimelineExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Timeline", "/motion/timeline");
}
