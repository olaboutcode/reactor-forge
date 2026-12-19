using Server.Forge.Motion;

namespace Server.Forge;

/// <summary>
/// Maps one motion document per recipe.
/// Each document is <c>ForgeMotionDsl.Write</c>. The sample page keeps the <c>MotionPlayer</c> and calls it.
/// </summary>
public static class GetMotionEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        FadeIn.Map(routes);
        FadeOut.Map(routes);
        SlideIn.Map(routes);
        SlideOut.Map(routes);
        ScaleIn.Map(routes);
        ScaleOut.Map(routes);
        Opacity.Map(routes);
        Translate.Map(routes);
        Anchor.Map(routes);
        Rotate.Map(routes);
        Perspective.Map(routes);
        Bounce.Map(routes);
        Bezier.Map(routes);
        Rate.Map(routes);
        Repeat.Map(routes);
        Timeline.Map(routes);
        FirstBeat.Map(routes);
        Spring.Map(routes);
        SpringTimeline.Map(routes);
        Settle.Map(routes);
        Color.Map(routes);
        ColorStops.Map(routes);
        Size.Map(routes);
        WidthToContent.Map(routes);
        HeightToContent.Map(routes);
        Corner.Map(routes);
        RadiusStops.Map(routes);
        Motion.Path.Map(routes);
        TrackFrames.Map(routes);
        StateFrames.Map(routes);
        Together.Map(routes);
        Target.Map(routes);
        Template.Map(routes);
        Rows.Map(routes);
        OnBind.Map(routes);
    }
}
