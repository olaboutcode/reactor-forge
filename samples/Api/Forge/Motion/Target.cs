using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// The recipe is on the stack. target is the child id title, so the child fades and slides.
/// </summary>
internal static class Target
{
    internal const string Id = "target";

    internal const string Version = "motion-target";

    internal const string Title = "Target";

    internal const string Note = "The recipe is on the stack. target is the child id title, so the child fades and slides.";

    internal const string Dsl = """
        ForgeMotionDsl
            .Player(
                "target",
                ForgeMotionDsl.Define(motion => motion
                    .FadeIn()
                    .SlideIn(SlideFrom.Left, 48)
                    .WithDuration(900)))
            .Target("title");
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/target");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/target", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionTarget");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            ForgeDsl.VStack(MotionViews.Title("Targeted child").Id("title")).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.FadeIn().SlideIn(SlideFrom.Left, 48).WithDuration(MotionViews.Duration)).Target("title"))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
