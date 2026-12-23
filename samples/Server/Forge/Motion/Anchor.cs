using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// AnchorX 0 and AnchorY 1 keep the bottom-left corner still while Scale runs from 1 to 1.6.
/// </summary>
internal static class Anchor
{
    internal const string Id = "anchor";

    internal const string Title = "Anchor";

    internal const string Note = "AnchorX 0 and AnchorY 1 keep the bottom-left corner still while Scale runs from 1 to 1.6.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .AnchorX(0)
            .AnchorY(1)
            .Scale(1, 1.6)
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/anchor");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes
            .MapGet("/motion/anchor", Handle)
            .WithName("GetMotionAnchor");

    private static IResult Handle(HttpRequest request)
    {
        var origin = $"{request.Scheme}://{request.Host}";
        return MotionPage.Serve(Title, Note, Dsl, App, Body(origin));
    }

    private static ComponentNode Body(string origin)
    {
        var player = ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion
            .AnchorX(0)
            .AnchorY(1)
            .Scale(1, 1.6)
            .WithDuration(MotionViews.Duration)));
        return MotionViews.Show(origin, Id, MotionViews.Square(MotionViews.Primary).Motion(player));
    }
}
