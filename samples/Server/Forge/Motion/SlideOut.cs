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
        routes.MapGet("/motion/slide-out", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionSlideOut");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Slide out").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.SlideOut(SlideFrom.Right, 96).WithDelay(600).WithDuration(MotionViews.Duration)))));
    }
}
