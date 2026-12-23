using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// The dot rises along the curve and returns to the same height on the right. orient is true.
/// </summary>
internal static class Path
{
    internal const string Id = "path";

    internal const string Title = "Path";

    internal const string Note = "The dot rises along the curve and returns to the same height on the right. orient is true.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .Path(
                "M24,120 C24,24 220,24 220,120",
                orient: true)
            .WithDuration(1400)
            .WithEasing("cubicInOut"));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/path");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/path", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionPath");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Stage(MotionViews.Dot().Motion(
                ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion =>
                    motion.Path("M24,120 C24,24 220,24 220,120", orient: true).WithDuration(1400).WithEasing("cubicInOut"))))));
    }
}
