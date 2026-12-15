using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Opacity runs from 1 to 0.25.
/// </summary>
internal static class Opacity
{
    internal const string Id = "opacity";

    internal const string Version = "motion-opacity";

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
        routes.MapGet("/motion/opacity", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionOpacity");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Opacity").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Opacity(1, 0.25).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
