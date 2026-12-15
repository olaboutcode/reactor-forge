using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Perspective is 0.004. RotateY runs from 0 to 70 degrees.
/// </summary>
internal static class Perspective
{
    internal const string Id = "perspective";

    internal const string Version = "motion-perspective";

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
        routes.MapGet("/motion/perspective", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionPerspective");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Card().Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Perspective(0.004).RotateY(0, 70).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
