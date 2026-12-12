namespace ReactorForge.DSL;

/// <summary>
/// An elliptical clip. Set the center and both radii.
/// </summary>
public sealed class EllipseGeometry
{
    internal bool HasCenter { get; private set; }

    internal bool HasRadiusX { get; private set; }

    internal bool HasRadiusY { get; private set; }

    internal double X { get; private set; }

    internal double Y { get; private set; }

    internal double RadiusXValue { get; private set; }

    internal double RadiusYValue { get; private set; }

    /// <summary>
    /// Sets the center.
    /// </summary>
    public EllipseGeometry Center(double x, double y)
    {
        HasCenter = true;
        X = x;
        Y = y;
        return this;
    }

    /// <summary>
    /// Sets the horizontal radius.
    /// </summary>
    public EllipseGeometry RadiusX(double radiusX)
    {
        HasRadiusX = true;
        RadiusXValue = radiusX;
        return this;
    }

    /// <summary>
    /// Sets the vertical radius.
    /// </summary>
    public EllipseGeometry RadiusY(double radiusY)
    {
        HasRadiusY = true;
        RadiusYValue = radiusY;
        return this;
    }
}
