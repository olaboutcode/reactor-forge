using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// FadeIn runs opacity from 0 to 1 over 900 milliseconds, on cubicOut.
/// </summary>
internal static class FadeIn
{
    internal const string Id = "fade-in";

    internal const string Title = "Fade in";

    internal const string Note = "FadeIn runs opacity from 0 to 1 over 900 milliseconds, on cubicOut.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .FadeIn()
            .WithDuration(900)
            .WithEasing("cubicOut"));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/fade-in");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/fade-in", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionFadeIn");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Fade in").Motion(
                ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion =>
                    motion.FadeIn().WithDuration(MotionViews.Duration).WithEasing("cubicOut")))));
    }
}
