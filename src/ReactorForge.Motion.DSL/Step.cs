#pragma warning disable MA0048 // Cases of one union share this file.
#pragma warning disable CA1716 // Step, Then, and And are the Reactor.Motion call names.

namespace ReactorForge.Motion.DSL;

/// <summary>
/// One Reactor.Motion call, stored in recipe order.
/// </summary>
public readonly union Step(
    FadeIn,
    FadeOut,
    SlideIn,
    SlideOut,
    ScaleIn,
    ScaleOut,
    Opacity,
    Translate,
    TranslateX,
    TranslateY,
    AnchorX,
    AnchorY,
    Scale,
    ScaleX,
    ScaleY,
    Rotate,
    RotateX,
    RotateY,
    Perspective,
    WithDuration,
    WithDelay,
    WithEasing,
    CubicBezier,
    WithRate,
    WithReduceMotion,
    Repeat,
    Yoyo,
    Stagger,
    Then,
    Add,
    And,
    WithSpring,
    Settle,
    WithPose,
    FromPlace,
    WithColorSpace,
    Path,
    BackgroundColor,
    ColorFrames,
    Width,
    Height,
    WidthToContent,
    HeightToContent,
    CornerRadius,
    RadiusFrames,
    Frames,
    Keyframes);

/// <summary>
/// Calls <c>FadeIn</c>.
/// </summary>
public sealed record class FadeIn;

/// <summary>
/// Calls <c>FadeOut</c>.
/// </summary>
public sealed record class FadeOut;

/// <summary>
/// Calls <c>SlideIn</c>.
/// </summary>
public sealed record class SlideIn(SlideFrom From, double Distance);

/// <summary>
/// Calls <c>SlideOut</c>.
/// </summary>
public sealed record class SlideOut(SlideFrom To, double Distance);

/// <summary>
/// Calls <c>ScaleIn</c>.
/// </summary>
public sealed record class ScaleIn(double From);

/// <summary>
/// Calls <c>ScaleOut</c>.
/// </summary>
public sealed record class ScaleOut(double To);

/// <summary>
/// Calls <c>Opacity</c>. A null <paramref name="From"/> is the to-only overload.
/// </summary>
public sealed record class Opacity(double? From, double To);

/// <summary>
/// Calls <c>Translate</c>. Null origins are the to-only overload.
/// </summary>
public sealed record class Translate(double? FromX, double? FromY, double X, double Y);

/// <summary>
/// Calls <c>TranslateX</c>.
/// </summary>
public sealed record class TranslateX(double? From, double To);

/// <summary>
/// Calls <c>TranslateY</c>.
/// </summary>
public sealed record class TranslateY(double? From, double To);

/// <summary>
/// Calls <c>AnchorX</c>.
/// </summary>
public sealed record class AnchorX(double? From, double To);

/// <summary>
/// Calls <c>AnchorY</c>.
/// </summary>
public sealed record class AnchorY(double? From, double To);

/// <summary>
/// Calls <c>Scale</c>.
/// </summary>
public sealed record class Scale(double? From, double To);

/// <summary>
/// Calls <c>ScaleX</c>.
/// </summary>
public sealed record class ScaleX(double? From, double To);

/// <summary>
/// Calls <c>ScaleY</c>.
/// </summary>
public sealed record class ScaleY(double? From, double To);

/// <summary>
/// Calls <c>Rotate</c>.
/// </summary>
public sealed record class Rotate(double? From, double To);

/// <summary>
/// Calls <c>RotateX</c>.
/// </summary>
public sealed record class RotateX(double? From, double To);

/// <summary>
/// Calls <c>RotateY</c>.
/// </summary>
public sealed record class RotateY(double? From, double To);

/// <summary>
/// Calls <c>Perspective</c>.
/// </summary>
public sealed record class Perspective(double Entry);

/// <summary>
/// Calls <c>WithDuration</c>.
/// </summary>
public sealed record class WithDuration(uint Milliseconds);

/// <summary>
/// Calls <c>WithDelay</c>.
/// </summary>
public sealed record class WithDelay(uint Milliseconds);

/// <summary>
/// Calls <c>WithEasing</c> with a built-in curve name.
/// </summary>
public sealed record class WithEasing(string Name);

/// <summary>
/// Calls <c>WithEasing</c> with <c>MotionCurve.CubicBezier</c>.
/// </summary>
public sealed record class CubicBezier(double X1, double Y1, double X2, double Y2);

/// <summary>
/// Calls <c>WithRate</c>.
/// </summary>
public sealed record class WithRate(double Rate);

/// <summary>
/// Calls <c>WithReduceMotion</c>.
/// </summary>
public sealed record class WithReduceMotion(bool Enabled);

/// <summary>
/// Calls <c>Repeat</c>.
/// </summary>
public sealed record class Repeat(int Count);

/// <summary>
/// Calls <c>Yoyo</c>.
/// </summary>
public sealed record class Yoyo(bool Enabled);

/// <summary>
/// Calls <c>Stagger</c>. Null columns and rows omit the grid.
/// </summary>
public sealed record class Stagger(uint StepMilliseconds, StaggerFrom From = StaggerFrom.Start, int? Columns = null, int? Rows = null);

/// <summary>
/// Calls <c>Then</c>. <paramref name="Target"/> is the bound view name. <paramref name="Index"/> is the bind index.
/// </summary>
public sealed record class Then(Motion Next, string? Id, string? Target, int Offset, int? Index = null);

/// <summary>
/// Calls <c>Add</c>. <paramref name="At"/> is milliseconds from the start.
/// </summary>
public sealed record class Add(Motion Child, uint At, string? Id, string? Target, int? Index = null);

/// <summary>
/// Calls <c>And</c>.
/// </summary>
public sealed record class And(Motion Other);

/// <summary>
/// Calls <c>WithSpring</c>.
/// </summary>
public sealed record class WithSpring(Spring Spring, double Velocity);

/// <summary>
/// Calls <c>Settle</c>. Tracks added before this call use the spring.
/// </summary>
public sealed record class Settle(Spring Spring, double Velocity);

/// <summary>
/// Calls <c>WithPose</c>.
/// </summary>
public sealed record class WithPose;

/// <summary>
/// Calls <c>FromPlace</c>.
/// </summary>
public sealed record class FromPlace;

/// <summary>
/// Calls <c>WithColorSpace</c>.
/// </summary>
public sealed record class WithColorSpace(ColorSpace Space);

/// <summary>
/// Calls <c>Path</c> with an SVG path string.
/// </summary>
public sealed record class Path(string Data, double From, double To, bool Orient);

/// <summary>
/// Calls <c>BackgroundColor</c>. A null <paramref name="From"/> is the to-only overload.
/// </summary>
public sealed record class BackgroundColor(string? From, string To);

/// <summary>
/// Calls <c>BackgroundColor</c> with color stops.
/// </summary>
public sealed record class ColorFrames(IReadOnlyList<KeyframeStop<string>> Stops);

/// <summary>
/// Calls <c>Width</c>.
/// </summary>
public sealed record class Width(double? From, double To);

/// <summary>
/// Calls <c>Height</c>.
/// </summary>
public sealed record class Height(double? From, double To);

/// <summary>
/// Calls <c>WidthToContent</c>.
/// </summary>
public sealed record class WidthToContent(double From);

/// <summary>
/// Calls <c>HeightToContent</c>.
/// </summary>
public sealed record class HeightToContent(double From);

/// <summary>
/// Calls <c>CornerRadius</c>. A null <paramref name="From"/> is the to-only overload.
/// </summary>
public sealed record class CornerRadius(Radius? From, Radius To);

/// <summary>
/// Calls <c>CornerRadius</c> with stops.
/// </summary>
public sealed record class RadiusFrames(IReadOnlyList<KeyframeStop<Radius>> Stops);

/// <summary>
/// Calls the numeric keyframe overload named by <paramref name="Call"/>.
/// </summary>
public sealed record class Frames(string Call, IReadOnlyList<KeyframeStop<double>> Stops);

/// <summary>
/// Calls <c>Keyframes</c>.
/// </summary>
public sealed record class Keyframes(IReadOnlyList<Keyframe> Frames);
