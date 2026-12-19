using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// SlideOut leaves toward the right after 600 milliseconds.
/// </summary>
internal static class SlideOut
{
    internal const string Id = "slide-out";

    internal const string Title = "Slide out";

    internal const string Note = "SlideOut leaves toward the right after 600 milliseconds.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .SlideOut(SlideFrom.Right, 96)
            .WithDelay(600)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/slide-out");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/slide-out", () => MotionPage.Serve(Title, Note, Dsl, App, Body())).WithName("GetMotionSlideOut");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Slide out").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.SlideOut(SlideFrom.Right, 96).WithDelay(600).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
