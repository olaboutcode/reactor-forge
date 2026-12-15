using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// SlideIn uses bounceOut and travels 80 points from the left.
/// </summary>
internal static class Bounce
{
    internal const string Id = "bounce";

    internal const string Version = "motion-bounce";

    internal const string Title = "Bounce";

    internal const string Note = "SlideIn uses bounceOut and travels 80 points from the left.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .SlideIn(SlideFrom.Left, 80)
            .WithEasing("bounceOut")
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/bounce");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/bounce", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionBounce");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Bounce").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 80).WithEasing("bounceOut").WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
