using ReactorForge.DSL;

namespace Api.Forge.Layout;

/// <summary>
/// The first child spans both rows. The other two sit in the second column.
/// </summary>
internal static class RowSpan
{
    internal const string Version = "layout-row-span";

    internal const string Title = "Row span";

    internal const string Note = "Each value is a literal. The first child is gridColumn 0, gridRow 0, and gridRowSpan 2, so it is as tall as both rows. The second is gridColumn 1 and gridRow 0. The third is gridColumn 1 and gridRow 1. columns is the literal *,* and rows is the literal Auto,Auto. Without these cells, the third child would be column 0 and row 1, on top of the tall child.";

    internal const string Dsl = """
        ForgeDsl
            .Grid(
                ForgeDsl
                    .Label(ForgeDsl.Lit("column 0, row 0, row span 2"))
                    .GridColumn(0)
                    .GridRow(0)
                    .GridRowSpan(2),
                ForgeDsl
                    .Label(ForgeDsl.Lit("column 1, row 0"))
                    .GridColumn(1)
                    .GridRow(0),
                ForgeDsl
                    .Label(ForgeDsl.Lit("column 1, row 1"))
                    .GridColumn(1)
                    .GridRow(1))
            .Columns("*,*")
            .Rows("Auto,Auto")
            .ColumnSpacing(12)
            .RowSpacing(12);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/layout/row-span");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/layout/row-span", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetLayoutRowSpan");

    private static ComponentNode Body()
    {
        return ForgeDsl
            .Grid(
                LayoutViews.Cell("column 0, row 0, row span 2", ExampleViews.Primary, 0, 0).GridRowSpan(2).HeightRequest(120),
                LayoutViews.Cell("column 1, row 0", ExampleViews.Magenta, 1, 0),
                LayoutViews.Cell("column 1, row 1", ExampleViews.Tertiary, 1, 1))
            .Columns("*,*")
            .Rows("Auto,Auto")
            .ColumnSpacing(12)
            .RowSpacing(12);
    }
}
