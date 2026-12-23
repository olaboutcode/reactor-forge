using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// Opacity runs from 1 to 0.25.
/// </summary>
internal static class Opacity
{
    internal const string Id = "opacity";

    internal const string Title = "Opacity";

    internal const string Note = "Opacity runs from 1 to 0.25.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .Opacity(1, 0.25)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/opacity");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/opacity", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionOpacity");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Opacity").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Opacity(1, 0.25).WithDuration(MotionViews.Duration)))));
    }
}
