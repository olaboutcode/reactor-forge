namespace ReactorForge.DSL;

/// <summary>
/// A rounded rectangular outline. Call <see cref="CornerRadius(double)"/> the way MauiReactor does.
/// </summary>
public sealed class RoundRectangle
{
    internal bool HasRadius { get; private set; }

    internal double TopLeft { get; private set; }

    internal double TopRight { get; private set; }

    internal double BottomLeft { get; private set; }

    internal double BottomRight { get; private set; }

    /// <summary>
    /// Uses one radius on every corner.
    /// </summary>
    public RoundRectangle CornerRadius(double uniformRadius)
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
    public RoundRectangle CornerRadius(double topLeft, double topRight, double bottomLeft, double bottomRight)
    {
        HasRadius = true;
        TopLeft = topLeft;
        TopRight = topRight;
        BottomLeft = bottomLeft;
        BottomRight = bottomRight;
        return this;
    }
}
