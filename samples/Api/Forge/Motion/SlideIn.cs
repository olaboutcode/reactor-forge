using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// SlideIn starts 96 points off the left edge.
/// </summary>
internal static class SlideIn
{
    internal const string Id = "slide-in";

    internal const string Version = "motion-slide-in";

    internal const string Title = "Slide in";

    internal const string Note = "SlideIn starts 96 points off the left edge.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .SlideIn(SlideFrom.Left, 96)
            .WithDuration(900)
            .WithEasing("cubicOut"));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/slide-in");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/slide-in", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionSlideIn");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Slide in").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 96).WithDuration(MotionViews.Duration).WithEasing("cubicOut")))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
