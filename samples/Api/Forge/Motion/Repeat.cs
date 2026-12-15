using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// TranslateX runs 64 points, then reverses. Repeat is 4, so the square travels forward and back four times.
/// </summary>
internal static class Repeat
{
    internal const string Id = "repeat";

    internal const string Version = "motion-repeat";

    internal const string Title = "Repeat";

    internal const string Note = "TranslateX runs 64 points, then reverses. Repeat is 4, so the square travels forward and back four times.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .TranslateX(0, 64)
            .WithDuration(500)
            .Repeat(4)
            .Yoyo());
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/repeat");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/repeat", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionRepeat");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Primary, 36).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.TranslateX(0, 64).WithDuration(500).Repeat(4).Yoyo()))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
