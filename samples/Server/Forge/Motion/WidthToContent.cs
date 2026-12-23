using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// WidthToContent starts at 20 and measures the label.
/// </summary>
internal static class WidthToContent
{
    internal const string Id = "width-to-content";

    internal const string Title = "Width to content";

    internal const string Note = "WidthToContent starts at 20 and measures the label.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .WidthToContent(20)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/width-to-content");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/width-to-content", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Body(MotionViews.Origin(request)))).WithName("GetMotionWidthToContent");

    private static ComponentNode Body(string origin)
    {
        return MotionViews.Show(
            origin,
            Id,
            MotionViews.Caption("Width follows the text").HeightRequest(36).Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.WidthToContent(20).WithDuration(MotionViews.Duration)))));
    }
}
