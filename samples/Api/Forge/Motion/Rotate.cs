using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Rotate runs from 0 to 180 degrees.
/// </summary>
internal static class Rotate
{
    internal const string Id = "rotate";

    internal const string Version = "motion-rotate";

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
        routes.MapGet("/motion/rotate", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionRotate");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Magenta).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Rotate(0, 180).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
