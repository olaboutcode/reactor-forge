using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Opacity stops at 0, 1, and 1. Scale stops at 0.8, 1.08 on cubicOut, and 1.
/// </summary>
internal static class TrackFrames
{
    internal const string Id = "track-frames";

    internal const string Version = "motion-track-frames";

    internal const string Title = "Track frames";

    internal const string Note = "Opacity stops at 0, 1, and 1. Scale stops at 0.8, 1.08 on cubicOut, and 1.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .Opacity(frames => frames
                .At(0, 0)
                .At(0.35, 1)
                .At(1, 1))
            .Scale(frames => frames
                .At(0, 0.8)
                .At(0.6, 1.08, "cubicOut")
                .At(1, 1))
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/track-frames");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/track-frames", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionTrackFrames");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Track frames").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Opacity(frames => frames.At(0, 0).At(0.35, 1).At(1, 1)).Scale(frames => frames.At(0, 0.8).At(0.6, 1.08, "cubicOut").At(1, 1)).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
