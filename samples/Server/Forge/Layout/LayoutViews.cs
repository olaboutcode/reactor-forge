using ReactorForge.DSL;

namespace Server.Forge.Layout;

/// <summary>
/// The tiles and boxes the layout examples place.
/// </summary>
internal static class LayoutViews
{
    internal static ComponentNode Tile(string caption, string color)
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

    internal static ComponentNode Cell(string caption, string color, double column, double row) => Tile(caption, color).GridColumn(column).GridRow(row);

    internal static ComponentNode Box(
        string caption,
        string color,
        double width,
        double height,
        AbsoluteLayoutFlags flags,
        double x,
        double y,
        double boundsWidth,
        double boundsHeight)
    {
        return ForgeDsl
            .Border(Caption(caption))
            .BackgroundColor(color)
            .Padding(12)
            .StrokeThickness(0)
            .StrokeCornerRadius(12)
            .WidthRequest(width)
            .HeightRequest(height)
            .AbsoluteLayoutFlags(flags)
            .AbsoluteLayoutBounds(x, y, boundsWidth, boundsHeight);
    }

    private static ComponentNode Caption(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(14)
            .TextColor(ExampleViews.White)
            .HorizontalTextAlignment(TextAlignment.Center);
    }
}
