using ReactorForge.DSL;

namespace Api.Forge.Layout;

/// <summary>
/// absoluteLayoutFlags and absoluteLayoutBounds are literals on each box.
/// </summary>
internal static class Flags
{
    internal const string Version = "layout-flags";

    internal const string Title = "Absolute flags";

    internal const string Note = "absoluteLayoutFlags and absoluteLayoutBounds are literals on each box. The first flags are None and the bounds are 12, 16, 180, 100, so the box sits 12 by 16 points from the origin and is 180 by 100 points. The second flags are PositionProportional and the bounds are 0.45, 0.55, 0.5, 0.35, so the position and the size are fractions of the layout.";

    internal const string Dsl = """
        ForgeDsl
            .AbsoluteLayout(
                ForgeDsl
                    .Label(ForgeDsl.Lit("None"))
                    .AbsoluteLayoutFlags(AbsoluteLayoutFlags.None)
                    .AbsoluteLayoutBounds(12, 16, 180, 100),
                ForgeDsl
                    .Label(ForgeDsl.Lit("PositionProportional"))
                    .AbsoluteLayoutFlags(
                        AbsoluteLayoutFlags.PositionProportional)
                    .AbsoluteLayoutBounds(0.45, 0.55, 0.5, 0.35))
            .HeightRequest(160);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/layout/flags");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/layout/flags", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetLayoutFlags");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .AbsoluteLayout(
                LayoutViews.Box(
                    "None",
                    ExampleViews.Primary,
                    180,
                    100,
                    AbsoluteLayoutFlags.None,
                    12,
                    16,
                    180,
                    100),
                LayoutViews.Box(
                    "PositionProportional",
                    ExampleViews.Magenta,
                    120,
                    56,
                    AbsoluteLayoutFlags.PositionProportional,
                    0.45,
                    0.55,
                    0.5,
                    0.35))
            .HeightRequest(160)
            .BackgroundColor(ExampleViews.Paper);
    }
}
