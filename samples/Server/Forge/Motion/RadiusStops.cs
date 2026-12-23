using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// The radius stops are square, then 8, then a wide top-left and bottom-left.
/// </summary>
internal static class RadiusStops
{
    internal const string Id = "radius-stops";

    internal const string Title = "Radius stops";

    internal const string Note = "The radius stops are square, then 8, then a wide top-left and bottom-left.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .CornerRadius(frames => frames
                .At(0, Radius.Uniform(0))
                .At(0.5, Radius.Uniform(8))
                .At(1, new Radius(28, 4, 28, 4)))
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/radius-stops");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/radius-stops", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionRadiusStops");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Square(MotionViews.Magenta, 88).CornerRadius(0).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.CornerRadius(frames => frames.At(0, Radius.Uniform(0)).At(0.5, Radius.Uniform(8)).At(1, new Radius(28, 4, 28, 4))).WithDuration(MotionViews.Duration)))));
    }
}
