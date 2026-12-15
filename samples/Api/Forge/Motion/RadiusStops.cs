using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// The radius stops are square, then 8, then a wide top-left and bottom-left.
/// </summary>
internal static class RadiusStops
{
    internal const string Id = "radius-stops";

    internal const string Version = "motion-radius-stops";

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
        routes.MapGet("/motion/radius-stops", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionRadiusStops");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Magenta, 88).CornerRadius(0).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.CornerRadius(frames => frames.At(0, Radius.Uniform(0)).At(0.5, Radius.Uniform(8)).At(1, new Radius(28, 4, 28, 4))).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
