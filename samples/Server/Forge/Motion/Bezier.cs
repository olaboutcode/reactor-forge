using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// SlideIn uses a cubic bezier and travels 80 points from the left.
/// </summary>
internal static class Bezier
{
    internal const string Id = "bezier";

    internal const string Title = "Bezier";

    internal const string Note = "SlideIn uses a cubic bezier and travels 80 points from the left.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .SlideIn(SlideFrom.Left, 80)
            .WithEasing(0.2, 0.8, 0.2, 1)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/bezier");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/bezier", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionBezier");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Bezier").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 80).WithEasing(0.2, 0.8, 0.2, 1).WithDuration(MotionViews.Duration)))));
    }
}
