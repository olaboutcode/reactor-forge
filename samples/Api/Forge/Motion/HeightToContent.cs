using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// HeightToContent starts at 20. The wrapped label has a width of 140.
/// </summary>
internal static class HeightToContent
{
    internal const string Id = "height-to-content";

    internal const string Version = "motion-height-to-content";

    internal const string Title = "Height to content";

    internal const string Note = "HeightToContent starts at 20. The wrapped label has a width of 140.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .HeightToContent(20)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/height-to-content");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/height-to-content", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionHeightToContent");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Caption("This sentence wraps, and the height follows the wrapped lines.").WidthRequest(140).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.HeightToContent(20).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
