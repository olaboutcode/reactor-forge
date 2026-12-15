using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// OnBind receives the player named on-bind and calls Forward. The label reads Bound.
/// </summary>
internal static class OnBind
{
    internal const string Id = "on-bind";

    internal const string Version = "motion-on-bind";

    internal const string Title = "On bind";

    internal const string Note = "OnBind receives the player named on-bind and calls Forward. The label starts at Waiting and reads Bound.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .FadeIn()
            .WithDuration(900)
            .WithEasing("cubicOut"));
        """;

    internal const string App = """
        ForgeMotion.OnBind((id, player) =>
        {
            if (id == "on-bind")
            {
                player.Forward();
            }
        });

        new ForgeView()
            .Url("http://localhost:5257/motion/on-bind");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/on-bind", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionOnBind");

    private static ComponentNode Body()
    {
        return MotionViews.Title("On bind").Motion(
            ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion =>
                motion.FadeIn().WithDuration(MotionViews.Duration).WithEasing("cubicOut"))));
    }
}
