using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// ScaleOut ends at 0.6 after 600 milliseconds.
/// </summary>
internal static class ScaleOut
{
    internal const string Id = "scale-out";

    internal const string Title = "Scale out";

    internal const string Note = "ScaleOut ends at 0.6 after 600 milliseconds.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .ScaleOut(0.6)
            .WithDelay(600)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/scale-out");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/scale-out", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionScaleOut");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Scale out").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.ScaleOut(0.6).WithDelay(600).WithDuration(MotionViews.Duration)))));
    }
}
