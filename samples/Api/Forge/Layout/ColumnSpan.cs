using ReactorForge.DSL;

namespace Api.Forge.Layout;

/// <summary>
/// gridColumn, gridRow, and gridColumnSpan are literals. One child spans both columns.
/// </summary>
internal static class ColumnSpan
{
    internal const string Version = "layout-column-span";

    internal const string Title = "Column and span";

    internal const string Note = "Each gridColumn, gridRow, and gridColumnSpan below is a literal. The first child is gridColumn 1 and gridRow 0, so it is on the right. The second is gridColumn 0 and gridRow 0, so it is on the left. The third is gridColumn 0, gridRow 1, and gridColumnSpan 2, so it fills both columns. columns is the literal *,* and rows is the literal Auto,Auto. A grid that placed children on its own would put the first child on the left.";

    internal const string Dsl = """
        ForgeDsl
            .Grid(
                ForgeDsl
                    .Label(ForgeDsl.Lit("column 1, row 0"))
                    .GridColumn(1)
                    .GridRow(0),
                ForgeDsl
                    .Label(ForgeDsl.Lit("column 0, row 0"))
                    .GridColumn(0)
                    .GridRow(0),
                ForgeDsl
                    .Label(ForgeDsl.Lit("column 0, row 1, span 2"))
                    .GridColumn(0)
                    .GridRow(1)
                    .GridColumnSpan(2))
            .Columns("*,*")
            .Rows("Auto,Auto")
            .ColumnSpacing(12)
            .RowSpacing(12);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/layout/column-span");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/layout/column-span", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetLayoutColumnSpan");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Grid(
                LayoutViews.Cell("column 1, row 0", ExampleViews.Primary, 1, 0),
                LayoutViews.Cell("column 0, row 0", ExampleViews.Magenta, 0, 0),
                LayoutViews.Cell("column 0, row 1, span 2", ExampleViews.Tertiary, 0, 1).GridColumnSpan(2))
            .Columns("*,*")
            .Rows("Auto,Auto")
            .ColumnSpacing(12)
            .RowSpacing(12);
    }
}
