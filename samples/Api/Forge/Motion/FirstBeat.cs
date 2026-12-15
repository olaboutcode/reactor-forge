using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// The first beat is the fade and the slide. Then adds the rotation. withDuration and withEasing apply to the beats that did not set their own.
/// </summary>
internal static class FirstBeat
{
    internal const string Id = "first-beat";

    internal const string Version = "motion-first-beat";

    internal const string Title = "First beat";

    internal const string Note = "The first beat is the fade and the slide. Then adds the rotation. withDuration and withEasing apply to the beats that did not set their own.";

    internal const string Dsl = """
        ForgeMotionDsl
            .Timeline(
                beat => beat
                    .FadeIn()
                    .SlideIn(SlideFrom.Right, 48),
                "intro")
            .Then(
                ForgeMotionDsl.Define(motion => motion
                    .Rotate(0, 12)
                    .WithDuration(240)),
                "turn")
            .WithDuration(700)
            .WithEasing("cubicOut");
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/first-beat");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/first-beat", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionFirstBeat");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("First beat").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Timeline(beat => beat.FadeIn().SlideIn(SlideFrom.Right, 48), "intro").Then(ForgeMotionDsl.Define(motion => motion.Rotate(0, 12).WithDuration(240)), "turn").WithDuration(700).WithEasing("cubicOut"))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
