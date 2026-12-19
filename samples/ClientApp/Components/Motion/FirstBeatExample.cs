namespace ClientApp.Components.Motion;

/// <summary>
/// The first beat is the fade and the slide. Then adds the rotation. withDuration and withEasing apply to the beats that did not set their own. The document defines the player and the buttons.
/// </summary>
internal sealed class FirstBeatExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("First beat", "/motion/first-beat");
}
