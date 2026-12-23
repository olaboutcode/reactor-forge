using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Server.Forge.Motion;

/// <summary>
/// The chip template carries FadeIn. Use places that template.
/// </summary>
internal static class Template
{
    internal const string Id = "chip";

    internal const string Title = "Template";

    internal const string Note = "The chip template carries FadeIn. Use places that template.";

    internal const string Dsl = """
        ForgeDsl
            .Document()
            .Define(
                "chip",
                ForgeDsl
                    .Label(ForgeDsl.Lit("Template"))
                    .Motion(ForgeMotionDsl.Player(
                        "chip",
                        ForgeMotionDsl.Define(motion => motion
                            .FadeIn()
                            .WithDuration(900)))))
            .Page(
                "show",
                ForgeDsl.Use("chip"),
                "Template");
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/template");
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/template", (HttpRequest request) => Serve(MotionViews.Origin(request))).WithName("GetMotionTemplate");

    private static IResult Serve(string origin)
    {
        var document = ForgeDsl
            .Document()
            .Define(
                "chip",
                MotionViews.Title("Template").Motion(
                    ForgeMotionDsl.Player(Id, ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(MotionViews.Duration)))))
            .Page(
                "show",
                ForgeDsl.VStack(
                    MotionViews.Note(Note),
                    ExampleViews.Code(Dsl, App),
                    MotionViews.Show(origin, Id, ForgeDsl.Use("chip")))
                    .Spacing(16)
                    .Padding(16)
                    .VStart(),
                Title);
        return Results.Text(ForgeMotionDsl.Write(document), "application/json");
    }
}
