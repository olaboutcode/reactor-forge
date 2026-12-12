namespace ReactorForge.DSL;

/// <summary>
/// A rounded rectangular clip. Call <see cref="Rect"/> and <see cref="CornerRadius(double)"/>.
/// </summary>
public sealed class RoundRectangleGeometry
{
    internal bool HasRect { get; private set; }

    internal bool HasRadius { get; private set; }

    internal double X { get; private set; }

    internal double Y { get; private set; }

    internal double Width { get; private set; }

    internal double Height { get; private set; }

    internal double TopLeft { get; private set; }

    internal double TopRight { get; private set; }

    internal double BottomLeft { get; private set; }

    internal double BottomRight { get; private set; }

    /// <summary>
    /// Sets the clip bounds. MauiReactor takes a <c>Rect</c>. These four numbers are that rect.
    /// </summary>
    public RoundRectangleGeometry Rect(double x, double y, double width, double height)
    {
        HasRect = true;
        X = x;
        Y = y;
        Width = width;
        Height = height;
        return this;
    }

    /// <summary>
    /// Uses one radius on every corner.
    /// </summary>
    public RoundRectangleGeometry CornerRadius(double uniformRadius)
    {
        HasRadius = true;
        TopLeft = uniformRadius;
        TopRight = uniformRadius;
        BottomLeft = uniformRadius;
        BottomRight = uniformRadius;
        return this;
    }

    /// <summary>
    /// Uses a radius for each corner, in the order top left, top right, bottom left, bottom right.
    /// </summary>
    public RoundRectangleGeometry CornerRadius(double topLeft, double topRight, double bottomLeft, double bottomRight)
    {
        HasRadius = true;
        TopLeft = topLeft;
        TopRight = topRight;
        BottomLeft = bottomLeft;
        BottomRight = bottomRight;
        return this;
    }
}
