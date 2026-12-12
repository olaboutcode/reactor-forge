namespace ReactorForge.DSL;

/// <summary>
/// Property helpers the generator does not emit as one literal.
/// </summary>
public static partial class ForgeDsl
{
    public static ComponentNode Center(this ComponentNode component) => component.HCenter().VCenter();

    public static ComponentNode HCenter(this ComponentNode component) => SetText(component, "horizontalOptions", "Center");

    public static ComponentNode HEnd(this ComponentNode component) => SetText(component, "horizontalOptions", "End");

    public static ComponentNode HFill(this ComponentNode component) => SetText(component, "horizontalOptions", "Fill");

    public static ComponentNode HStart(this ComponentNode component) => SetText(component, "horizontalOptions", "Start");

    public static ComponentNode Columns(this ComponentNode component, params string[] widths) => Tracks(component, "columns", widths);

    public static ComponentNode IsBusy(this ComponentNode component, bool value) => SetFlag(component, "isBusy", value);

    public static ComponentNode IsBusy(this ComponentNode component, Expr value) => SetProperty(component, "isBusy", value);

    public static ComponentNode Rows(this ComponentNode component, params string[] heights) => Tracks(component, "rows", heights);

    public static ComponentNode SafeAreaEdges(this ComponentNode component, SafeAreaEdges edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        return edges.Left == edges.Top && edges.Left == edges.Right && edges.Left == edges.Bottom
            ? SetText(component, "safeAreaEdges", edges.Left.ToString())
            : SetObject(
                component,
                "safeAreaEdges",
                Object()
                    .Set("left", edges.Left.ToString())
                    .Set("top", edges.Top.ToString())
                    .Set("right", edges.Right.ToString())
                    .Set("bottom", edges.Bottom.ToString()));
    }

    public static ComponentNode CornerRadius(this ComponentNode component, double topLeft, double topRight, double bottomLeft, double bottomRight) => SetCorners(component, "cornerRadius", topLeft, topRight, bottomLeft, bottomRight);

    public static ComponentNode StrokeCornerRadius(this ComponentNode component, double topLeft, double topRight, double bottomLeft, double bottomRight) => SetCorners(component, "strokeCornerRadius", topLeft, topRight, bottomLeft, bottomRight);

    public static ComponentNode Header(this ComponentNode component, ComponentNode header)
    {
        ArgumentNullException.ThrowIfNull(header);
        return SetProperty(component, "header", header);
    }

    public static ComponentNode Footer(this ComponentNode component, ComponentNode footer)
    {
        ArgumentNullException.ThrowIfNull(footer);
        return SetProperty(component, "footer", footer);
    }

    public static ComponentNode EmptyView(this ComponentNode component, ComponentNode empty)
    {
        ArgumentNullException.ThrowIfNull(empty);
        return SetProperty(component, "emptyView", empty);
    }

    public static ComponentNode IndicatorTemplate(this ComponentNode component, ComponentNode template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return SetProperty(component, "indicatorTemplate", template);
    }

    public static ComponentNode Threshold(this ComponentNode component, uint value) => SetNumber(component, "threshold", value);

    public static ComponentNode Clip(this ComponentNode component, RectangleGeometry geometry)
    {
        ArgumentNullException.ThrowIfNull(geometry);
        return geometry.HasRect
            ? SetObject(component, "clip", Object().Set("type", "Rectangle").Set("x", geometry.X).Set("y", geometry.Y).Set("width", geometry.Width).Set("height", geometry.Height))
            : throw new ArgumentException("A rectangle clip needs Rect.", nameof(geometry));
    }

    public static ComponentNode Clip(this ComponentNode component, EllipseGeometry geometry)
    {
        ArgumentNullException.ThrowIfNull(geometry);
        return geometry.HasCenter && geometry.HasRadiusX && geometry.HasRadiusY
            ? SetObject(component, "clip", Object().Set("type", "Ellipse").Set("x", geometry.X).Set("y", geometry.Y).Set("radiusX", geometry.RadiusXValue).Set("radiusY", geometry.RadiusYValue))
            : throw new ArgumentException("An ellipse clip needs Center, RadiusX, and RadiusY.", nameof(geometry));
    }

    public static ComponentNode Clip(this ComponentNode component, RoundRectangleGeometry geometry)
    {
        ArgumentNullException.ThrowIfNull(geometry);
        if (!geometry.HasRect)
        {
            throw new ArgumentException("A round rectangle clip needs Rect.", nameof(geometry));
        }

        var clip = Object().Set("type", "RoundRectangle").Set("x", geometry.X).Set("y", geometry.Y).Set("width", geometry.Width).Set("height", geometry.Height);
        return SetObject(component, "clip", geometry.HasRadius ? AddRadius(clip, geometry.TopLeft, geometry.TopRight, geometry.BottomLeft, geometry.BottomRight) : clip);
    }

    public static ComponentNode ContentLayout(this ComponentNode component, ButtonContentLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return SetObject(component, "contentLayout", Object().Set("position", layout.Position.ToString()).Set("spacing", layout.Spacing));
    }

    public static ComponentNode ItemsLayout(this ComponentNode component, VerticalLinearItemsLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return SetObject(component, "itemsLayout", Object().Set("orientation", "Vertical"));
    }

    public static ComponentNode ItemsLayout(this ComponentNode component, HorizontalLinearItemsLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return SetObject(component, "itemsLayout", Object().Set("orientation", "Horizontal"));
    }

    public static ComponentNode ItemsLayout(this ComponentNode component, VerticalGridItemsLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return SetObject(component, "itemsLayout", Object().Set("orientation", "Vertical").Set("span", layout.Span));
    }

    public static ComponentNode ItemsLayout(this ComponentNode component, HorizontalGridItemsLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return SetObject(component, "itemsLayout", Object().Set("orientation", "Horizontal").Set("span", layout.Span));
    }

    public static ComponentNode Shadow(this ComponentNode component, string brush, double radius, double opacity, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(brush);
        return SetObject(
            component,
            "shadow",
            Object()
                .Set("brush", brush)
                .Set("radius", radius)
                .Set("opacity", opacity)
                .Set("offset", Object().Set("x", x).Set("y", y)));
    }

    public static ComponentNode StrokeDashArray(this ComponentNode component, params double[] dashes)
    {
        ArgumentNullException.ThrowIfNull(dashes);
        if (dashes.Length == 0)
        {
            throw new ArgumentException("A dash list needs a length.", nameof(dashes));
        }

        var text = new string[dashes.Length];
        for (var index = 0; index < dashes.Length; index++)
        {
            text[index] = dashes[index].ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        return SetText(component, "strokeDashArray", string.Join(',', text));
    }

    public static ComponentNode StrokeShape(this ComponentNode component, Rectangle shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        return SetObject(component, "strokeShape", Object().Set("type", "Rectangle"));
    }

    public static ComponentNode StrokeShape(this ComponentNode component, Ellipse shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        return SetObject(component, "strokeShape", Object().Set("type", "Ellipse"));
    }

    public static ComponentNode StrokeShape(this ComponentNode component, RoundRectangle shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        var stroke = Object().Set("type", "RoundRectangle");
        return SetObject(component, "strokeShape", shape.HasRadius ? AddRadius(stroke, shape.TopLeft, shape.TopRight, shape.BottomLeft, shape.BottomRight) : stroke);
    }

    public static ComponentNode VCenter(this ComponentNode component) => SetText(component, "verticalOptions", "Center");

    public static ComponentNode VEnd(this ComponentNode component) => SetText(component, "verticalOptions", "End");

    public static ComponentNode VFill(this ComponentNode component) => SetText(component, "verticalOptions", "Fill");

    public static ComponentNode VStart(this ComponentNode component) => SetText(component, "verticalOptions", "Start");

    private static FieldMap AddRadius(FieldMap fields, double topLeft, double topRight, double bottomLeft, double bottomRight) =>
        topLeft == topRight && topLeft == bottomLeft && topLeft == bottomRight
            ? fields.Set("cornerRadius", topLeft)
            : fields.Set("cornerRadius", Object().Set("topLeft", topLeft).Set("topRight", topRight).Set("bottomLeft", bottomLeft).Set("bottomRight", bottomRight));

    private static ComponentNode SetCorners(ComponentNode component, string name, double topLeft, double topRight, double bottomLeft, double bottomRight) => SetObject(component, name, Object().Set("topLeft", topLeft).Set("topRight", topRight).Set("bottomLeft", bottomLeft).Set("bottomRight", bottomRight));

    private static ComponentNode SetNumber(ComponentNode component, string name, double value) => SetProperty(component, name, new Literal(new Number(value)));

    private static ComponentNode SetFlag(ComponentNode component, string name, bool value) => SetProperty(component, name, new Literal(new Flag(value)));

    private static ComponentNode SetText(ComponentNode component, string name, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return SetProperty(component, name, new Literal(new Text(value)));
    }

    private static ComponentNode SetThickness(ComponentNode component, string name, double left, double top, double right, double bottom) => SetProperty(component, name, new Thickness(left, top, right, bottom));

    private static ComponentNode SetRect(ComponentNode component, string name, double x, double y, double width, double height) => SetObject(component, name, Object().Set("x", x).Set("y", y).Set("width", width).Set("height", height));

    private static ComponentNode SetObject(ComponentNode component, string name, FieldMap value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return SetProperty(component, name, value.ToFields());
    }

    private static ComponentNode Tracks(ComponentNode component, string name, string[] tracks)
    {
        ArgumentNullException.ThrowIfNull(tracks);
        return tracks.Length == 0
            ? throw new ArgumentException("A track list needs a length.", nameof(tracks))
            : SetText(component, name, string.Join(',', tracks));
    }
}
