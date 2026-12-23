using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// The timeline default is 700 milliseconds and cubicOut, and it waits 200 milliseconds. Add places the fade and the slide. Then places the scale.
/// </summary>
internal static class Timeline
{
    internal const string Id = "timeline";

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
        routes.MapGet("/motion/timeline", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionTimeline");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Timeline").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Timeline(duration: 700, easing: "cubicOut", delay: 200).Add(ForgeMotionDsl.Define(motion => motion.FadeIn().SlideIn(SlideFrom.Left, 48)), id: "intro").Then(ForgeMotionDsl.Define(motion => motion.Scale(1, 1.12).WithDuration(240)), "pulse"))));
    }
}
