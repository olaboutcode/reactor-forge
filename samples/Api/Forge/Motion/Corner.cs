using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// CornerRadius runs from 0 to 36.
/// </summary>
internal static class Corner
{
    internal const string Id = "corner";

    internal const string Version = "motion-corner";

    internal const string Title = "Corner";

    internal const string Note = "CornerRadius runs from 0 to 36.";

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/corner", () => MotionPage.Serve(Version, Title, Note, Body())).WithName("GetMotionCorner");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Primary, 88).CornerRadius(0).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.CornerRadius(0, 36).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
