using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// Perspective is 0.004. RotateY runs from 0 to 70 degrees.
/// </summary>
internal static class Perspective
{
    internal const string Id = "perspective";

    internal const string Title = "Perspective";

    internal const string Note = "Perspective is 0.004. RotateY runs from 0 to 70 degrees.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .Perspective(0.004)
            .RotateY(0, 70)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/perspective");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/perspective", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionPerspective");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Card().Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Perspective(0.004).RotateY(0, 70).WithDuration(MotionViews.Duration)))));
    }
}
