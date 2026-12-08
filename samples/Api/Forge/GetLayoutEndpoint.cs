using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the layout document.
/// A grid with no cell fills two columns. A set cell is kept.
/// Absolute flags are set, and layout bounds are not a document property.
/// </summary>
public static class GetLayoutEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Paper = "#F7F5F2";

    private const string Primary = "#512BD4";

    private const string Tertiary = "#2B0B98";

    private const string Magenta = "#D600AA";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/layout", Handle).WithName("GetLayout");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(LayoutDocument()));

    private static ForgeDocument LayoutDocument()
    {
        return ForgeDsl
            .Document("layout")
            .Page(
                "show",
                Page(),
                "Layout");
    }

    private static ComponentNode Page()
    {
        return ForgeDsl
            .ScrollView(Body())
            .VFill();
    }

    private static ComponentNode Body()
    {
        return Stack(
            Heading("No cells"),
            Note("These four children set no gridColumn and no gridRow. A grid with several children and no cell places them in two columns. The first child is column 0 and row 0. The second is column 1 and row 0. The third is column 0 and row 1. The fourth is column 1 and row 1."),
            NoCells(),
            Heading("Column and span"),
            Note("Each gridColumn, gridRow, and gridColumnSpan below is a literal. The first child is gridColumn 1 and gridRow 0, so it is on the right. The second is gridColumn 0 and gridRow 0, so it is on the left. The third is gridColumn 0, gridRow 1, and gridColumnSpan 2, so it fills both columns. columns is the literal *,* and rows is the literal Auto,Auto. A grid that placed children on its own would put the first child on the left."),
            ColumnAndSpan(),
            Heading("Row span"),
            Note("Each value is a literal. The first child is gridColumn 0, gridRow 0, and gridRowSpan 2, so it is as tall as both rows. The second is gridColumn 1 and gridRow 0. The third is gridColumn 1 and gridRow 1. columns is the literal *,* and rows is the literal Auto,Auto. Without these cells, the third child would be column 0 and row 1, on top of the tall child."),
            RowSpan(),
            Heading("Absolute flags"),
            Note("absoluteLayoutFlags is a literal on each box. The first is None. The second is PositionProportional. Layout bounds are a rectangle, and a rectangle is not a document property, so the flag does not choose a position. Both boxes stay at the origin. The second box is shorter, so the first box stays visible under it."),
            Flags());
    }

    private static ComponentNode NoCells()
    {
        return ForgeDsl
            .Grid(
                Tile("column 0, row 0", Primary),
                Tile("column 1, row 0", Magenta),
                Tile("column 0, row 1", Tertiary),
                Tile("column 1, row 1", Ink))
            .ColumnSpacing(12)
            .RowSpacing(12);
    }

    private static ComponentNode ColumnAndSpan()
    {
        return ForgeDsl
            .Grid(
                Cell(
                    "column 1, row 0",
                    Primary,
                    1,
                    0),
                Cell(
                    "column 0, row 0",
                    Magenta,
                    0,
                    0),
                SpanBoth())
            .Columns("*,*")
            .Rows("Auto,Auto")
            .ColumnSpacing(12)
            .RowSpacing(12);
    }

    private static ComponentNode RowSpan()
    {
        return ForgeDsl
            .Grid(
                Tall(),
                Cell(
                    "column 1, row 0",
                    Magenta,
                    1,
                    0),
                Cell(
                    "column 1, row 1",
                    Tertiary,
                    1,
                    1))
            .Columns("*,*")
            .Rows("Auto,Auto")
            .ColumnSpacing(12)
            .RowSpacing(12);
    }

    private static ComponentNode Flags()
    {
        return ForgeDsl
            .AbsoluteLayout(
                Box(
                    "None",
                    Primary,
                    180,
                    100,
                    "None"),
                Box(
                    "PositionProportional",
                    Magenta,
                    120,
                    56,
                    "PositionProportional"))
            .HeightRequest(160)
            .BackgroundColor(Paper);
    }

    private static ComponentNode SpanBoth()
    {
        return Cell(
                "column 0, row 1, span 2",
                Tertiary,
                0,
                1)
            .GridColumnSpan(2);
    }

    private static ComponentNode Tall()
    {
        return Cell(
                "column 0, row 0, row span 2",
                Primary,
                0,
                0)
            .GridRowSpan(2)
            .HeightRequest(120);
    }

    private static ComponentNode Cell(string caption, string color, double column, double row)
    {
        return Tile(caption, color)
            .GridColumn(column)
            .GridRow(row);
    }

    private static ComponentNode Tile(string caption, string color)
    {
        return ForgeDsl
            .Border(Caption(caption))
            .BackgroundColor(color)
            .Padding(12)
            .StrokeThickness(0)
            .StrokeCornerRadius(12)
            .HFill()
            .VFill();
    }

    private static ComponentNode Box(string caption, string color, double width, double height, string flags)
    {
        return ForgeDsl
            .Border(Caption(caption))
            .BackgroundColor(color)
            .Padding(12)
            .StrokeThickness(0)
            .StrokeCornerRadius(12)
            .WidthRequest(width)
            .HeightRequest(height)
            .AbsoluteLayoutFlags(flags);
    }

    private static ComponentNode Caption(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(14)
            .TextColor("#FFFFFF")
            .HorizontalTextAlignment("Center");
    }

    private static ComponentNode Stack(params ComponentNode[] children)
    {
        return ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .VStart();
    }

    private static ComponentNode Heading(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Ink);
    }

    private static ComponentNode Note(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Muted);
    }
}
