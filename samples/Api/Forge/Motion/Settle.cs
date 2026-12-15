using ReactorForge.DSL;
using ReactorForge.Motion.DSL;
using SpringPreset = ReactorForge.Motion.DSL.Spring;

namespace Api.Forge.Motion;

/// <summary>
/// Settle springs the translate that is already on the recipe. The spring is snappy.
/// </summary>
internal static class Settle
{
    internal const string Id = "settle";

    internal const string Version = "motion-settle";

    internal const string Title = "Settle";

    internal const string Note = "Settle springs the translate that is already on the recipe. The spring is snappy.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .TranslateX(0, 80)
            .Settle(Spring.Snappy));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/settle");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/settle", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionSettle");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Primary, 36).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.TranslateX(0, 80).Settle(SpringPreset.Snappy)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
