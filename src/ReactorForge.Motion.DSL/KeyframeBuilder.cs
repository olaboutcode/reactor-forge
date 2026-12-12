using ReactorForge.Motion.DSL.Internals;

namespace ReactorForge.Motion.DSL;

/// <summary>
/// Stop list for one track. Offsets are fractions of that motion, from 0 to 1.
/// The easing on a stop is the curve into that stop. A null easing uses the motion easing.
/// </summary>
public sealed class KeyframeBuilder<T>
{
    private readonly List<KeyframeStop<T>> _stops = [];

    /// <summary>
    /// The stops appended so far.
    /// </summary>
    internal IReadOnlyList<KeyframeStop<T>> Stops => _stops;

    /// <summary>
    /// Appends a stop and returns this builder.
    /// </summary>
    public KeyframeBuilder<T> At(double offset, T value, string? easing = null)
    {
        if (easing is not null && !EasingNames.Is(easing))
        {
            throw new ArgumentException($"No easing is named '{easing}'.", nameof(easing));
        }

        _stops.Add(new KeyframeStop<T>(Finite(offset, nameof(offset)), Check(value), easing, null));
        return this;
    }

    /// <summary>
    /// Appends a stop whose curve is <c>MotionCurve.CubicBezier</c>.
    /// </summary>
    public KeyframeBuilder<T> At(double offset, T value, double x1, double y1, double x2, double y2)
    {
        var curve = new CubicBezier(Finite(x1, nameof(x1)), Finite(y1, nameof(y1)), Finite(x2, nameof(x2)), Finite(y2, nameof(y2)));
        _stops.Add(new KeyframeStop<T>(Finite(offset, nameof(offset)), Check(value), null, curve));
        return this;
    }

    private static T Check(T value) => value switch
    {
        double number when !double.IsFinite(number) => throw new ArgumentOutOfRangeException(nameof(value)),
        Radius radius when !Finite(radius) => throw new ArgumentOutOfRangeException(nameof(value)),
        string { Length: 0 } => throw new ArgumentException("A color is empty.", nameof(value)),
        _ => value,
    };

    private static bool Finite(Radius radius) =>
        double.IsFinite(radius.TopLeft) &&
        double.IsFinite(radius.TopRight) &&
        double.IsFinite(radius.BottomLeft) &&
        double.IsFinite(radius.BottomRight);

    private static double Finite(double value, string name) =>
        double.IsFinite(value) ? value : throw new ArgumentOutOfRangeException(name);
}
