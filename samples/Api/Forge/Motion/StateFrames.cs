using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// Each whole-state keyframe sets the properties named in that step. Omitted properties hold the last value.
/// </summary>
internal static class StateFrames
{
    internal const string Id = "state-frames";

    internal const string Version = "motion-state-frames";

    internal const string Title = "State frames";

    internal const string Note = "Each whole-state keyframe sets the properties named in that step. Omitted properties hold the last value.";

    internal const string Dsl = """
        ForgeMotionDsl.Define(motion => motion
            .Keyframes(
                (0, state => state.Scale(0.8).Opacity(0.2)),
                (0.45, state => state.Scale(1.15)),
                (1, state => state.Scale(1).Opacity(1)))
            .WithDuration(900));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/state-frames");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/state-frames", () => MotionPage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetMotionStateFrames");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            MotionViews.Title("State frames").Motion(ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.Keyframes((0, state => state.Scale(0.8).Opacity(0.2)), (0.45, state => state.Scale(1.15)), (1, state => state.Scale(1).Opacity(1))).WithDuration(MotionViews.Duration)))),
            ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
            ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
        .Spacing(16);
    }
}
