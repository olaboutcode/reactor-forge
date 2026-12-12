using ReactorForge.DSL;
using ReactorForge.Motion.DSL;
using SpringPreset = ReactorForge.Motion.DSL.Spring;

namespace Api.Forge.Motion;

/// <summary>
/// WithSpring uses the gentle spring. The square moves 120 points on X.
/// </summary>
internal static class Spring
{
    internal const string Id = "spring";

    internal const string Version = "motion-spring";

    internal const string Title = "Gentle spring";

    internal const string Note = "WithSpring uses the gentle spring. The square moves 120 points on X.";

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/spring", () => MotionPage.Serve(Version, Title, Note, Body())).WithName("GetMotionSpring");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.TranslateX(0, 120).WithSpring(SpringPreset.Gentle)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
