using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Both squares travel 140 points. The second sets withRate to 2, so that travel takes half the time.
/// </summary>
internal static class Rate
{
    internal const string Steady = "rate";

    internal const string Fast = "rate-fast";

    internal const string Version = "motion-rate";

    internal const string Title = "Rate";

    internal const string Note = "Both squares travel 140 points. The second sets withRate to 2, so that travel takes half the time.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .TranslateX(0, 140)
            .WithDuration(1200));

        ForgeMotionDsl.Define(motion => motion
            .TranslateX(0, 140)
            .WithDuration(1200)
            .WithRate(2));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/rate");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/rate", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionRate");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            Mark("1200 ms"),
            MotionViews.Square(MotionViews.Primary, 36).Motion(
                ForgeMotionDsl.Player(Steady, ForgeMotionDsl.Define(motion => motion.TranslateX(0, 140).WithDuration(1200)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Steady),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Steady),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Steady),
            Mark("Rate 2"),
            MotionViews.Square(MotionViews.Magenta, 36).Motion(
                ForgeMotionDsl.Player(Fast, ForgeMotionDsl.Define(motion => motion.TranslateX(0, 140).WithDuration(1200).WithRate(2)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Fast),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Fast),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Fast))
        .Spacing(16);
    }

    private static ComponentNode Mark(string text) =>
        ForgeDsl.Label(ForgeDsl.Lit(text)).FontSize(13).TextColor(MotionViews.Muted);
}
