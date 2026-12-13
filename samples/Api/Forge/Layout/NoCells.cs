using ReactorForge.DSL;

namespace Api.Forge.Layout;

/// <summary>
/// These four children set no gridColumn and no gridRow. A grid with several children and no cell places them in two columns. The first child is column 0 and row 0. The second is column 1 and row 0. The third is column 0 and row 1. The fourth is column 1 and row 1.
/// </summary>
internal static class NoCells
{
    internal const string Version = "layout-no-cells";

    internal const string Title = "No cells";

    internal const string Note = "These four children set no gridColumn and no gridRow. A grid with several children and no cell places them in two columns. The first child is column 0 and row 0. The second is column 1 and row 0. The third is column 0 and row 1. The fourth is column 1 and row 1.";

    internal const string Dsl = """
        ForgeDsl
            .Grid(
                ForgeDsl.Label(ForgeDsl.Lit("column 0, row 0")),
                ForgeDsl.Label(ForgeDsl.Lit("column 1, row 0")),
                ForgeDsl.Label(ForgeDsl.Lit("column 0, row 1")),
                ForgeDsl.Label(ForgeDsl.Lit("column 1, row 1")))
            .ColumnSpacing(12)
            .RowSpacing(12);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/layout/no-cells");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/layout/no-cells", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetLayoutNoCells");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Grid(
                LayoutViews.Tile("column 0, row 0", ExampleViews.Primary),
                LayoutViews.Tile("column 1, row 0", ExampleViews.Magenta),
                LayoutViews.Tile("column 0, row 1", ExampleViews.Tertiary),
                LayoutViews.Tile("column 1, row 1", ExampleViews.Ink))
            .ColumnSpacing(12)
            .RowSpacing(12);
    }
}
