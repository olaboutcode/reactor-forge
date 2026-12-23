using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// HeightToContent starts at 20. The wrapped label has a width of 140.
/// </summary>
internal static class HeightToContent
{
    internal const string Id = "height-to-content";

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
        routes.MapGet("/motion/height-to-content", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionHeightToContent");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Caption("This sentence wraps, and the height follows the wrapped lines.").WidthRequest(140).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.HeightToContent(20).WithDuration(MotionViews.Duration)))));
    }
}
