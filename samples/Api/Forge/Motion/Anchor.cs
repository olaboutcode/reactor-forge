using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>AnchorX 0 and AnchorY 1 keep the bottom-left corner still while Scale runs from 1 to 1.6.</summary>
internal static class Anchor
{
    internal const string Id = "anchor";

    internal const string Version = "motion-anchor";

    internal const string Title = "Anchor";

    internal const string Note = "AnchorX 0 and AnchorY 1 keep the bottom-left corner still while Scale runs from 1 to 1.6.";

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/anchor", () => MotionPage.Serve(Version, Title, Note, Body())).WithName("GetMotionAnchor");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.AnchorX(0).AnchorY(1).Scale(1, 1.6).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
