using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// The timeline default is 700 milliseconds and cubicOut, and it waits 200 milliseconds. Add places the fade and the slide. Then places the scale.
/// </summary>
internal static class Timeline
{
    internal const string Id = "timeline";

    internal const string Version = "motion-timeline";

    internal const string Title = "Timeline";

    internal const string Note = "The timeline default is 700 milliseconds and cubicOut, and it waits 200 milliseconds. Add places the fade and the slide. Then places the scale.";

    internal const string Dsl = """
        ForgeMotionDsl
            .Timeline(duration: 700, easing: "cubicOut", delay: 200)
            .Add(
                ForgeMotionDsl.Define(motion => motion
                    .FadeIn()
                    .SlideIn(SlideFrom.Left, 48)),
                id: "intro")
            .Then(
                ForgeMotionDsl.Define(motion => motion
                    .Scale(1, 1.12)
                    .WithDuration(240)),
                "pulse");
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/timeline");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/timeline", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionTimeline");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Timeline").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Timeline(duration: 700, easing: "cubicOut", delay: 200).Add(ForgeMotionDsl.Define(motion => motion.FadeIn().SlideIn(SlideFrom.Left, 48)), id: "intro").Then(ForgeMotionDsl.Define(motion => motion.Scale(1, 1.12).WithDuration(240)), "pulse"))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
