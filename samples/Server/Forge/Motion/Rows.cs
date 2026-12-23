using ReactorForge.DSL;
using ReactorForge.Motion.DSL;
using DocumentMotion = ReactorForge.Motion.DSL.Motion;

namespace Server.Forge.Motion;

/// <summary>
/// One fades in. Two slides in from the left. Three scales up from 0.4. Each row binds its own recipe.
/// </summary>
internal static class Rows
{
    internal const string One = "row-one";

    internal const string Two = "row-two";

    internal const string Three = "row-three";

    internal const string Title = "Rows";

    internal const string Note = "One fades in. Two slides in from the left. Three scales up from 0.4. Each row binds its own recipe.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Path("title"))
                    .Motion(ForgeMotionDsl.Player(
                        "row-one",
                        ForgeMotionDsl.Define(motion => motion
                            .FadeIn()
                            .WithDuration(900))))
                    .Case(ForgeDsl.Eq(
                        ForgeDsl.Path("title"),
                        ForgeDsl.Lit("One"))),
                ForgeDsl
                    .Label(ForgeDsl.Path("title"))
                    .Default())
            .Items(ForgeDsl.Path("rows"));
        """;

    internal const string App = """
        builder.UseReactorForge(c => c.ConfigureMotion());

        new ForgeView()
            .Url("http://localhost:5257/motion/rows")
            .Data(data);
        """;

    internal const string Data = """
        {
          "rows": [
            { "title": "One" },
            { "title": "Two" },
            { "title": "Three" }
          ]
        }
        """;

    internal static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/motion/rows", (HttpRequest request) => MotionPage.Serve(Title, Note, Dsl, App, Data, Body(MotionViews.Origin(request)))).WithName("GetMotionRows");

    private static ComponentNode Body(string origin) =>
        ForgeDsl.VStack(
            Row(origin, "One", One, motion => motion.FadeIn()),
            Row(origin, "Two", Two, motion => motion.SlideIn(SlideFrom.Left, 96)),
            Row(origin, "Three", Three, motion => motion.ScaleIn(0.4)),
            ForgeDsl.Label(ForgeDsl.Path("title")).Default())
        .Items(ForgeDsl.Path("rows"))
        .Spacing(8);

    private static ComponentNode Row(string origin, string title, string id, Func<DocumentMotion, DocumentMotion> recipe)
    {
        return MotionViews.Show(
            origin,
            id,
            MotionViews.Text(ForgeDsl.Path("title")).Motion(
                ForgeMotionDsl.Player(id, ForgeMotionDsl.Define(motion => recipe(motion).WithDuration(MotionViews.Duration)))))
        .Case(ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit(title)));
    }
}
