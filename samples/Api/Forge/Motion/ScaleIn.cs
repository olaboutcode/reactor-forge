using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// ScaleIn starts at 0.6.
/// </summary>
internal static class ScaleIn
{
    internal const string Id = "scale-in";

    internal const string Version = "motion-scale-in";

    internal const string Title = "Scale in";

    internal const string Note = "ScaleIn starts at 0.6.";

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/scale-in", () => MotionPage.Serve(Version, Title, Note, Body())).WithName("GetMotionScaleIn");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Scale in").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.ScaleIn(0.6).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
