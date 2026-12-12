using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// The chip template carries FadeIn. Use places that template.
/// </summary>
internal static class Template
{
    internal const string Id = "chip";

    internal const string Version = "motion-template";

    internal const string Title = "Template";

    internal const string Note = "The chip template carries FadeIn. Use places that template.";

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/template", () => Serve()).WithName("GetMotionTemplate");

    private static IResult Serve()
    {
        var document = ForgeDsl
            .Document(Version)
            .Define(
                "chip",
                MotionViews.Title("Template").Motion(
                    ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(MotionViews.Duration)))))
            .Page(
                "show",
                ForgeDsl.ScrollView(
                    ForgeDsl.VStack(
                        MotionViews.Note(Note),
                        ForgeDsl.Use("chip"),
                        ForgeDsl.Button(ForgeDsl.Lit("Play")).Forward(Id),
                        ForgeDsl.Button(ForgeDsl.Lit("Reverse")).Reverse(Id),
                        ForgeDsl.Button(ForgeDsl.Lit("Reset")).Reset(Id))
                        .Spacing(16)
                        .Padding(24)
                        .VStart())
                    .VFill(),
                Title);
        return Results.Text(ForgeMotionDsl.Write(document), "application/json");
    }
}
