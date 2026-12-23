using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// The color stops are purple, magenta, then the darker purple.
/// </summary>
internal static class ColorStops
{
    internal const string Id = "color-stops";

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
        routes.MapGet("/motion/color-stops", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionColorStops");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Paint(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.BackgroundColor(frames => frames.At(0, MotionViews.Primary).At(0.5, MotionViews.Magenta).At(1, "#2B0B98")).WithColorSpace(ColorSpace.Rgb).WithDuration(MotionViews.Duration)))));
    }
}
