using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// BackgroundColor runs from the purple to the magenta in RGB.
/// </summary>
internal static class Color
{
    internal const string Id = "color";

    internal const string Version = "motion-color";

    internal const string Title = "Color";

    internal const string Note = "BackgroundColor runs from the purple to the magenta in RGB.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .BackgroundColor("#512BD4", "#D600AA")
            .WithColorSpace(ColorSpace.Rgb)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/color");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/color", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionColor");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Paint(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.BackgroundColor(MotionViews.Primary, MotionViews.Magenta).WithColorSpace(ColorSpace.Rgb).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
