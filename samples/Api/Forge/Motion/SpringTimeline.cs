using ReactorForge.DSL;
using ReactorForge.Motion.DSL;
using SpringPreset = ReactorForge.Motion.DSL.Spring;

namespace Api.Forge.Motion;

/// <summary>
/// The timeline spring is snappy, and springVelocity is 2. The beat moves 120 points on X.
/// </summary>
internal static class SpringTimeline
{
    internal const string Id = "spring-timeline";

    internal const string Version = "motion-spring-timeline";

    internal const string Title = "Snappy spring";

    internal const string Note = "The timeline spring is snappy, and springVelocity is 2. The beat moves 120 points on X.";

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/spring-timeline", () => MotionPage.Serve(Version, Title, Note, Body())).WithName("GetMotionSpringTimeline");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Magenta).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Timeline(spring: SpringPreset.Snappy, springVelocity: 2).Add(ForgeMotionDsl.Define(motion => motion.TranslateX(0, 120))))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
