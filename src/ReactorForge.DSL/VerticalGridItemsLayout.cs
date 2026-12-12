namespace ReactorForge.DSL;

/// <summary>
/// Lays collection items out in a vertical grid.
/// </summary>
public sealed class VerticalGridItemsLayout
{
    /// <summary>
    /// A vertical grid whose span is 1.
    /// </summary>
    public VerticalGridItemsLayout() => Span = 1;

    /// <summary>
    /// A vertical grid with <paramref name="span"/> columns.
    /// </summary>
    public VerticalGridItemsLayout(int span)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span);
        Span = span;
    }

    internal int Span { get; }
}
