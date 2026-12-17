using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge.Motion;

/// <summary>
/// AnchorX 0 and AnchorY 1 keep the bottom-left corner still while Scale runs from 1 to 1.6.
/// </summary>
internal static class Anchor
{
    internal const string Id = "anchor";

    internal const string Version = "motion-anchor-2";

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
        return MotionPage.Serve(Version, Title, Note, Dsl, App, Body(origin));
    }

    private static ComponentNode Body(string origin)
    {
        var motion = ForgeMotionDsl.Define(motion => motion
            .AnchorX(0)
            .AnchorY(1)
            .Scale(1, 1.6)
            .WithDuration(MotionViews.Duration));
        var player = ForgeMotionDsl.Player(Id, motion);

        ComponentNode controlButton(string image)
            => ForgeDsl.Border(
                ForgeDsl
                    .Image(ForgeDsl.Lit(origin + "/images/" + image))
                    .Aspect(Aspect.AspectFit)
                    .HeightRequest(22)
                    .WidthRequest(22)
                    .VCenter()
            )
            .BackgroundColor(MotionViews.Ink)
            .StrokeCornerRadius(22)
            .HeightRequest(44)
            .WidthRequest(44)
            .Stroke("#DEDEDE")
            .StrokeThickness(1);

        return ForgeDsl.VStack(
            ForgeDsl
                .Grid(
                    controlButton("play_fill.svg").GridColumn(0).Forward(Id),
                    controlButton("rewind_fill.svg").GridColumn(1).Reverse(Id)
                )
                .ColumnSpacing(16)
                .Columns("auto,auto")
                .Rows("*")
                .HStart(),

            MotionViews
                .Square(MotionViews.Primary)
                .Motion(player)
        )
        .MinimumHeightRequest(400)
        .Spacing(16);
    }
}
