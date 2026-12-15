using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Translate moves 48 points right and 24 points down.
/// </summary>
internal static class Translate
{
    internal const string Id = "translate";

    internal const string Version = "motion-translate";

    internal const string Title = "Translate";

    internal const string Note = "Translate moves 48 points right and 24 points down.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .Translate(0, 0, 48, 24)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/translate");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/translate", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionTranslate");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Translate(0, 0, 48, 24).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
