namespace ReactorForge.DSL;

/// <summary>
/// Lays collection items out in a horizontal grid.
/// </summary>
public sealed class HorizontalGridItemsLayout
{
    /// <summary>
    /// A horizontal grid whose span is 1.
    /// </summary>
    public HorizontalGridItemsLayout() => Span = 1;

    /// <summary>
    /// A horizontal grid with <paramref name="span"/> rows.
    /// </summary>
    public HorizontalGridItemsLayout(int span)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span);
        Span = span;
    }

    internal int Span { get; }
}
