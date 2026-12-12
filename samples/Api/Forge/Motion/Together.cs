using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// And plays the fade and the slide from the bottom in one recipe.
/// </summary>
internal static class Together
{
    internal const string Id = "together";

    internal const string Version = "motion-together";

    internal const string Title = "Together";

    internal const string Note = "And plays the fade and the slide from the bottom in one recipe.";

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/together", () => MotionPage.Serve(Version, Title, Note, Body())).WithName("GetMotionTogether");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("Together").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.FadeIn().And(ForgeMotionDsl.Define(slide => slide.SlideIn(SlideFrom.Bottom, 36))).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
