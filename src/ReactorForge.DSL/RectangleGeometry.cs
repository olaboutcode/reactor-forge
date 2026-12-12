namespace ReactorForge.DSL;

/// <summary>
/// A rectangular clip. Call <see cref="Rect"/> with x, y, width, and height.
/// </summary>
public sealed class RectangleGeometry
{
    internal bool HasRect { get; private set; }

    internal double X { get; private set; }

    internal double Y { get; private set; }

    internal double Width { get; private set; }

    internal double Height { get; private set; }

    /// <summary>
    /// Sets the clip bounds. MauiReactor takes a <c>Rect</c>. These four numbers are that rect.
    /// </summary>
    public RectangleGeometry Rect(double x, double y, double width, double height)
    {
        HasRect = true;
        X = x;
        Y = y;
        Width = width;
        Height = height;
        return this;
    }
}
