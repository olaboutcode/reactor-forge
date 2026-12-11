namespace ReactorForge.DSL;

/// <summary>Property helpers the generator does not emit as one literal.</summary>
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

    public static ComponentNode SafeAreaEdges(this ComponentNode component, SafeArea horizontal, SafeArea vertical) => SafeAreaEdges(component, horizontal, vertical, horizontal, vertical);

    public static ComponentNode SafeAreaEdges(this ComponentNode component, SafeArea left, SafeArea top, SafeArea right, SafeArea bottom)
    {
        return SetObject(
            component,
            "safeAreaEdges",
            Object()
                .Set("left", left.ToString())
                .Set("top", top.ToString())
                .Set("right", right.ToString())
                .Set("bottom", bottom.ToString()));
    }

    public static ComponentNode CornerRadius(this ComponentNode component, CornerRadii radii)
    {
        return radii switch
        {
            UniformCorner uniform => SetNumber(component, "cornerRadius", uniform.Radius),
            DistinctCorners corners => SetCorners(component, "cornerRadius", corners),
            _ => throw new ArgumentException("A corner radius is one number or four corners.", nameof(radii)),
        };
    }

    public static ComponentNode CornerRadius(this ComponentNode component, double topLeft, double topRight, double bottomLeft, double bottomRight) => CornerRadius(component, new DistinctCorners(topLeft, topRight, bottomLeft, bottomRight));

    public static ComponentNode StrokeCornerRadius(this ComponentNode component, CornerRadii radii)
    {
        return radii switch
        {
            UniformCorner uniform => SetNumber(component, "strokeCornerRadius", uniform.Radius),
            DistinctCorners corners => SetCorners(component, "strokeCornerRadius", corners),
            _ => throw new ArgumentException("A corner radius is one number or four corners.", nameof(radii)),
        };
    }

    public static ComponentNode StrokeCornerRadius(this ComponentNode component, double topLeft, double topRight, double bottomLeft, double bottomRight) => StrokeCornerRadius(component, new DistinctCorners(topLeft, topRight, bottomLeft, bottomRight));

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

    public static ComponentNode Clip(this ComponentNode component, double x, double y, double width, double height) => Clip(component, new ClipRectangle(x, y, width, height));

    public static ComponentNode Clip(this ComponentNode component, ClipShape shape)
    {
        return shape switch
        {
            ClipRectangle rectangle => RectangleClip(component, rectangle),
            ClipEllipse ellipse => EllipseClip(component, ellipse),
            ClipRoundRectangle round => RoundClip(component, round),
            _ => throw new ArgumentException("A clip is a rectangle, an ellipse, or a round rectangle.", nameof(shape)),
        };
    }

    public static ComponentNode ContentLayout(this ComponentNode component, ContentPosition position, double spacing) => SetObject(component, "contentLayout", Object().Set("position", position.ToString()).Set("spacing", spacing));

    public static ComponentNode ItemsLayout(this ComponentNode component, ItemsOrientation orientation) => SetObject(component, "itemsLayout", Object().Set("orientation", orientation.ToString()));

    public static ComponentNode ItemsLayout(this ComponentNode component, ItemsOrientation orientation, int span) => SetObject(component, "itemsLayout", Object().Set("orientation", orientation.ToString()).Set("span", span));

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

    public static ComponentNode StrokeShape(this ComponentNode component, StrokeShape shape)
    {
        return shape switch
        {
            Rectangle => SetObject(component, "strokeShape", Object().Set("type", "Rectangle")),
            Ellipse => SetObject(component, "strokeShape", Object().Set("type", "Ellipse")),
            RoundRectangle round => SetObject(
                component,
                "strokeShape",
                Object().Set("type", "RoundRectangle").Set("cornerRadius", round.CornerRadius)),
            _ => throw new ArgumentException("A stroke shape is a rectangle, an ellipse, or a round rectangle.", nameof(shape)),
        };
    }

    private static ComponentNode RectangleClip(ComponentNode component, ClipRectangle rectangle)
    {
        return SetObject(
            component,
            "clip",
            Object()
                .Set("type", "Rectangle")
                .Set("x", rectangle.X)
                .Set("y", rectangle.Y)
                .Set("width", rectangle.Width)
                .Set("height", rectangle.Height));
    }

    private static ComponentNode EllipseClip(ComponentNode component, ClipEllipse ellipse)
    {
        return SetObject(
            component,
            "clip",
            Object()
                .Set("type", "Ellipse")
                .Set("x", ellipse.X)
                .Set("y", ellipse.Y)
                .Set("radiusX", ellipse.RadiusX)
                .Set("radiusY", ellipse.RadiusY));
    }

    private static ComponentNode RoundClip(ComponentNode component, ClipRoundRectangle round)
    {
        return SetObject(
            component,
            "clip",
            Object()
                .Set("type", "RoundRectangle")
                .Set("x", round.X)
                .Set("y", round.Y)
                .Set("width", round.Width)
                .Set("height", round.Height)
                .Set("cornerRadius", round.CornerRadius));
    }

    public static ComponentNode VCenter(this ComponentNode component) => SetText(component, "verticalOptions", "Center");

    public static ComponentNode VEnd(this ComponentNode component) => SetText(component, "verticalOptions", "End");

    public static ComponentNode VFill(this ComponentNode component) => SetText(component, "verticalOptions", "Fill");

    public static ComponentNode VStart(this ComponentNode component) => SetText(component, "verticalOptions", "Start");

    private static ComponentNode SetCorners(ComponentNode component, string name, DistinctCorners corners) => SetObject(component, name, Object().Set("topLeft", corners.TopLeft).Set("topRight", corners.TopRight).Set("bottomLeft", corners.BottomLeft).Set("bottomRight", corners.BottomRight));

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
