using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// FadeIn runs opacity from 0 to 1 over 900 milliseconds, on cubicOut.
/// </summary>
internal static class FadeIn
{
    internal const string Id = "fade-in";

    internal const string Version = "motion-fade-in";

    internal const string Title = "Fade in";

    internal const string Note = "FadeIn runs opacity from 0 to 1 over 900 milliseconds, on cubicOut.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .FadeIn()
            .WithDuration(900)
            .WithEasing("cubicOut"));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/fade-in");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/fade-in", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionFadeIn");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Fade in").Motion(
                ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion =>
                    motion.FadeIn().WithDuration(MotionViews.Duration).WithEasing("cubicOut")))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
