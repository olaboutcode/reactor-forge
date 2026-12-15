using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// FadeOut waits 600 milliseconds, then runs opacity to 0.
/// </summary>
internal static class FadeOut
{
    internal const string Id = "fade-out";

    internal const string Version = "motion-fade-out";

    internal const string Title = "Fade out";

    internal const string Note = "FadeOut waits 600 milliseconds, then runs opacity to 0.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .FadeOut()
            .WithDelay(600)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/fade-out");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/fade-out", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionFadeOut");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Fade out").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.FadeOut().WithDelay(600).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
