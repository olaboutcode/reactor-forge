using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Width runs from 48 to 180. Height runs from 48 to 96.
/// </summary>
internal static class Size
{
    internal const string Id = "size";

    internal const string Version = "motion-size";

    internal const string Title = "Size";

    internal const string Note = "Width runs from 48 to 180. Height runs from 48 to 96.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .Width(48, 180)
            .Height(48, 96)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/size");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/size", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionSize");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Square(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Width(48, 180).Height(48, 96).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
