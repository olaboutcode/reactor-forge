namespace ClientApp.Components.Motion;

/// <summary>
/// The chip template carries FadeIn. Use places that template. The document defines the player and the buttons.
/// </summary>
internal sealed class TemplateExample : Component
{
    public override VisualNode Render() =>
        MotionChrome.Page("Template", "/motion/template");
}
