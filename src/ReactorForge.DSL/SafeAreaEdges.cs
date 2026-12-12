namespace ReactorForge.DSL;

/// <summary>
/// Safe-area behavior for each edge. The same constructors as <c>Microsoft.Maui.SafeAreaEdges</c>.
/// </summary>
public sealed class SafeAreaEdges
{
    /// <summary>
    /// Every edge uses <see cref="SafeAreaRegions.Default"/>.
    /// </summary>
    public static SafeAreaEdges Default { get; } = new(SafeAreaRegions.Default);

    /// <summary>
    /// Every edge uses <see cref="SafeAreaRegions.None"/>.
    /// </summary>
    public static SafeAreaEdges None { get; } = new(SafeAreaRegions.None);

    /// <summary>
    /// Every edge uses <see cref="SafeAreaRegions.All"/>.
    /// </summary>
    public static SafeAreaEdges All { get; } = new(SafeAreaRegions.All);

    /// <summary>
    /// Every edge uses <see cref="SafeAreaRegions.Container"/>.
    /// </summary>
    public static SafeAreaEdges Container { get; } = new(SafeAreaRegions.Container);

    /// <summary>
    /// Initializes edges that all use <paramref name="uniformValue"/>.
    /// </summary>
    public SafeAreaEdges(SafeAreaRegions uniformValue)
    {
        Left = uniformValue;
        Top = uniformValue;
        Right = uniformValue;
        Bottom = uniformValue;
    }

    /// <summary>
    /// Initializes the horizontal edges and the vertical edges.
    /// </summary>
    public SafeAreaEdges(SafeAreaRegions horizontal, SafeAreaRegions vertical)
    {
        Left = horizontal;
        Right = horizontal;
        Top = vertical;
        Bottom = vertical;
    }

    /// <summary>
    /// Initializes each edge.
    /// </summary>
    public SafeAreaEdges(SafeAreaRegions left, SafeAreaRegions top, SafeAreaRegions right, SafeAreaRegions bottom)
    {
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
    }

    /// <summary>
    /// The left edge.
    /// </summary>
    public SafeAreaRegions Left { get; }

    /// <summary>
    /// The top edge.
    /// </summary>
    public SafeAreaRegions Top { get; }

    /// <summary>
    /// The right edge.
    /// </summary>
    public SafeAreaRegions Right { get; }

    /// <summary>
    /// The bottom edge.
    /// </summary>
    public SafeAreaRegions Bottom { get; }
}
