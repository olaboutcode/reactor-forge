using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// FadeOut waits 600 milliseconds, then runs opacity to 0.
/// </summary>
internal static class FadeOut
{
    internal const string Id = "fade-out";

    internal const string Title = "Fade out";

    internal const string Note = "FadeOut waits 600 milliseconds, then runs opacity to 0.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .FadeOut()
            .WithDelay(600)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/fade-out");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/fade-out", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionFadeOut");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Fade out").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.FadeOut().WithDelay(600).WithDuration(MotionViews.Duration)))));
    }
}
