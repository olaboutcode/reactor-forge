using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// Rotate runs from 0 to 180 degrees.
/// </summary>
internal static class Rotate
{
    internal const string Id = "rotate";

    internal const string Title = "Rotate";

    internal const string Note = "Rotate runs from 0 to 180 degrees.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .Rotate(0, 180)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/rotate");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/rotate", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionRotate");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Square(MotionViews.Magenta).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Rotate(0, 180).WithDuration(MotionViews.Duration)))));
    }
}
