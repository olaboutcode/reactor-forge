namespace ReactorForge.Internals;

/// <summary>
/// Offsets and focus written back onto a node that kept its id.
/// </summary>
internal static class PlaceMark
{
    internal static readonly BindableProperty HorizontalOffsetProperty = BindableProperty.CreateAttached(
        "HorizontalOffset",
        typeof(double),
        typeof(PlaceMark),
        0d);

    internal static readonly BindableProperty VerticalOffsetProperty = BindableProperty.CreateAttached(
        "VerticalOffset",
        typeof(double),
        typeof(PlaceMark),
        0d);

    internal static readonly BindableProperty FocusedProperty = BindableProperty.CreateAttached(
        "Focused",
        typeof(bool),
        typeof(PlaceMark),
        false);
}
