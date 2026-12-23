using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// CornerRadius runs from 0 to 36.
/// </summary>
internal static class Corner
{
    internal const string Id = "corner";

    internal const string Title = "Corner";

    internal const string Note = "CornerRadius runs from 0 to 36.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .CornerRadius(0, 36)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/corner");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/corner", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionCorner");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Square(MotionViews.Primary, 88).CornerRadius(0).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.CornerRadius(0, 36).WithDuration(MotionViews.Duration)))));
    }
}
