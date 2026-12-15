using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// SlideIn uses a cubic bezier and travels 80 points from the left.
/// </summary>
internal static class Bezier
{
    internal const string Id = "bezier";

    internal const string Version = "motion-bezier";

    internal const string Title = "Bezier";

    internal const string Note = "SlideIn uses a cubic bezier and travels 80 points from the left.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .SlideIn(SlideFrom.Left, 80)
            .WithEasing(0.2, 0.8, 0.2, 1)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/bezier");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/bezier", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionBezier");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Bezier").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 80).WithEasing(0.2, 0.8, 0.2, 1).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
