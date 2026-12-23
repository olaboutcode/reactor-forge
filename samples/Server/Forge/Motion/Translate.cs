using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// Translate moves 48 points right and 24 points down.
/// </summary>
internal static class Translate
{
    internal const string Id = "translate";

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
        routes.MapGet("/motion/translate", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionTranslate");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Square(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Translate(0, 0, 48, 24).WithDuration(MotionViews.Duration)))));
    }
}
