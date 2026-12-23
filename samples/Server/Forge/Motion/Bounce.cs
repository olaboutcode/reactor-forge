using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// SlideIn uses bounceOut and travels 80 points from the left.
/// </summary>
internal static class Bounce
{
    internal const string Id = "bounce";

    internal const string Title = "Bounce";

    internal const string Note = "SlideIn uses bounceOut and travels 80 points from the left.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .SlideIn(SlideFrom.Left, 80)
            .WithEasing("bounceOut")
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/bounce");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/bounce", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionBounce");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Bounce").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 80).WithEasing("bounceOut").WithDuration(MotionViews.Duration)))));
    }
}
