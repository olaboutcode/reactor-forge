using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// SlideIn starts 96 points off the left edge.
/// </summary>
internal static class SlideIn
{
    internal const string Id = "slide-in";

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
        routes.MapGet("/motion/slide-in", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionSlideIn");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Slide in").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 96).WithDuration(MotionViews.Duration).WithEasing("cubicOut")))));
    }
}
