using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// ScaleIn starts at 0.6.
/// </summary>
internal static class ScaleIn
{
    internal const string Id = "scale-in";

    internal const string Title = "Scale in";

    internal const string Note = "ScaleIn starts at 0.6.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .ScaleIn(0.6)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/scale-in");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/scale-in", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionScaleIn");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Scale in").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.ScaleIn(0.6).WithDuration(MotionViews.Duration)))));
    }
}
