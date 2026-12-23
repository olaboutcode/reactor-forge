using ReactorForge.DSL;
using ReactorForge.Motion.DSL;
using SpringPreset = ReactorForge.Motion.DSL.Spring;

namespace Server.Forge.Motion;

/// <summary>
/// WithSpring uses the gentle spring. The square moves 120 points on X.
/// </summary>
internal static class Spring
{
    internal const string Id = "spring";

    internal const string Title = "Gentle spring";

    internal const string Note = "WithSpring uses the gentle spring. The square moves 120 points on X.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .TranslateX(0, 120)
            .WithSpring(Spring.Gentle));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/spring");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/spring", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionSpring");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Square(MotionViews.Primary).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.TranslateX(0, 120).WithSpring(SpringPreset.Gentle)))));
    }
}
