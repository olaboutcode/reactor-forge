using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// And plays the fade and the slide from the bottom in one recipe.
/// </summary>
internal static class Together
{
    internal const string Id = "together";

    internal const string Title = "Together";

    internal const string Note = "And plays the fade and the slide from the bottom in one recipe.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .FadeIn()
            .And(ForgeMotionDsl.Define(slide => slide
                .SlideIn(SlideFrom.Bottom, 36)))
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/together");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/together", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionTogether");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Title("Together").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.FadeIn().And(ForgeMotionDsl.Define(slide => slide.SlideIn(SlideFrom.Bottom, 36))).WithDuration(MotionViews.Duration)))));
    }
}
