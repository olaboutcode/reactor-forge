using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// The color stops are purple, magenta, then the darker purple.
/// </summary>
internal static class ColorStops
{
    internal const string Id = "color-stops";

    internal const string Version = "motion-color-stops";

    internal const string Title = "Color stops";

    internal const string Note = "The color stops are purple, magenta, then the darker purple.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .BackgroundColor(frames => frames
                .At(0, "#512BD4")
                .At(0.5, "#D600AA")
                .At(1, "#2B0B98"))
            .WithColorSpace(ColorSpace.Rgb)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/color-stops");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/color-stops", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionColorStops");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Paint(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.BackgroundColor(frames => frames.At(0, MotionViews.Primary).At(0.5, MotionViews.Magenta).At(1, "#2B0B98")).WithColorSpace(ColorSpace.Rgb).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
