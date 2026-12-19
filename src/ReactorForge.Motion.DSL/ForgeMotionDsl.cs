using System.Runtime.CompilerServices;
using System.Text.Json;
using ReactorForge.Document;
using ReactorForge.Motion.DSL.Internals;

namespace ReactorForge.Motion.DSL;

/// <summary>
/// Records Reactor.Motion calls on a Reactor.Forge document.
/// The calls stay in order. This builder does not play a recipe.
/// </summary>
public static class ForgeMotionDsl
{
    /// <summary>
    /// Starts a recipe, as <c>Motion.Define</c> starts from <c>Motion.None</c>.
    /// </summary>
    public static Motion Define(Func<Motion, Motion> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        return configure(new Motion(null, [])) ?? throw new ArgumentNullException(nameof(configure));
    }

    /// <summary>
    /// Calls <c>Motion.Timeline</c>. <paramref name="duration"/> and <paramref name="easing"/> are defaults for beats that did not set their own.
    /// </summary>
    public static Motion Timeline(
        uint? duration = null,
        string? easing = null,
        uint delay = 0,
        int repeat = 1,
        bool yoyo = false,
        double rate = 1,
        bool? reduceMotion = null,
        Stagger? stagger = null,
        ColorSpace colorSpace = ColorSpace.Hsv,
        double? perspective = null,
        Spring? spring = null,
        double springVelocity = 0,
        bool pose = false)
    {
        return easing is not null && !EasingNames.Is(easing)
            ? throw new ArgumentException($"No easing is named '{easing}'.", nameof(easing))
            : Open(duration, easing, null, delay, repeat, yoyo, rate, reduceMotion, stagger, colorSpace, perspective, spring, springVelocity, pose);
    }

    /// <summary>
    /// Calls <c>Motion.Timeline</c> with <c>MotionCurve.CubicBezier</c> as the default beat curve.
    /// </summary>
    public static Motion Timeline(
        CubicBezier easing,
        uint? duration = null,
        uint delay = 0,
        int repeat = 1,
        bool yoyo = false,
        double rate = 1,
        bool? reduceMotion = null,
        Stagger? stagger = null,
        ColorSpace colorSpace = ColorSpace.Hsv,
        double? perspective = null,
        Spring? spring = null,
        double springVelocity = 0,
        bool pose = false)
    {
        ArgumentNullException.ThrowIfNull(easing);
        return Open(duration, null, easing, delay, repeat, yoyo, rate, reduceMotion, stagger, colorSpace, perspective, spring, springVelocity, pose);
    }

    /// <summary>
    /// Calls <c>Motion.Timeline(configure, id)</c>. Later steps are applied to that timeline.
    /// </summary>
    public static Motion Timeline(Func<Motion, Motion> configure, string? id = null)
    {
        ArgumentNullException.ThrowIfNull(configure);
        var beat = configure(new Motion(null, [])) ?? throw new ArgumentNullException(nameof(configure));
        if (beat.Timeline is not null)
        {
            throw new ArgumentException("The first beat is a recipe, not a timeline.", nameof(configure));
        }

        var timeline = new Timeline(null, null, null, 0, 1, false, 1, null, null, ColorSpace.Hsv, null, null, 0, false, beat, Blank(id, nameof(id)));
        return new Motion(null, [], timeline);
    }

    /// <summary>
    /// The child id bind uses as the view name. The recipe itself has no views.
    /// </summary>
    public static Motion Target(this Motion motion, string target)
    {
        ArgumentNullException.ThrowIfNull(motion);
        ArgumentException.ThrowIfNullOrEmpty(target);
        return motion with { Target = target };
    }

    /// <summary>
    /// Names the <c>MotionPlayer</c> for this recipe. A timeline beat id is a different name.
    /// </summary>
    public static Motion Id(this Motion motion, string id)
    {
        ArgumentNullException.ThrowIfNull(motion);
        ArgumentException.ThrowIfNullOrEmpty(id);
        return motion with { Id = id };
    }

    /// <summary>
    /// Names <paramref name="motion"/>.
    /// Pass this same value to <see cref="Forward(Motion)"/>, <see cref="Reverse(Motion)"/>, <see cref="Pause(Motion)"/>, <see cref="Reset(Motion)"/>, or <see cref="Resume(Motion)"/>.
    /// </summary>
    public static Motion Player(string id, Motion motion) => Id(motion, id);

    /// <summary>
    /// A tap calls <c>Forward</c> on <paramref name="player"/>.
    /// </summary>
    public static PlayerCall Forward(Motion player) => Named(player, "forward");

    /// <summary>
    /// A tap calls <c>Reverse</c> on <paramref name="player"/>.
    /// </summary>
    public static PlayerCall Reverse(Motion player) => Named(player, "reverse");

    /// <summary>
    /// A tap calls <c>Pause</c> on <paramref name="player"/>.
    /// </summary>
    public static PlayerCall Pause(Motion player) => Named(player, "pause");

    /// <summary>
    /// A tap calls <c>Reset</c> on <paramref name="player"/>.
    /// </summary>
    public static PlayerCall Reset(Motion player) => Named(player, "reset");

    /// <summary>
    /// A tap calls <c>Resume</c> on <paramref name="player"/>.
    /// </summary>
    public static PlayerCall Resume(Motion player) => Named(player, "resume");

    /// <summary>
    /// Listens for <paramref name="source"/> and runs <paramref name="call"/>.
    /// <paramref name="source"/> is <c>tap</c>. Call this last. A later <c>with</c> drops it.
    /// The tap does nothing until that player exists. A finished player ignores another forward until <c>Reset</c>.
    /// </summary>
    public static ComponentNode On(this ComponentNode node, string source, PlayerCall call)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(call);
        ArgumentException.ThrowIfNullOrEmpty(source);
        return string.Equals(source, "tap", StringComparison.Ordinal)
            ? Call(node, call.Method, call.Id)
            : throw new ArgumentException("A player call listens for tap.", nameof(source));
    }

    /// <summary>
    /// Calls <c>FadeIn</c>.
    /// </summary>
    public static Motion FadeIn(this Motion motion) => Append(motion, new FadeIn());

    /// <summary>
    /// Calls <c>FadeOut</c>.
    /// </summary>
    public static Motion FadeOut(this Motion motion) => Append(motion, new FadeOut());

    /// <summary>
    /// Calls <c>SlideIn</c>. The default distance is 24.
    /// </summary>
    public static Motion SlideIn(this Motion motion, SlideFrom from, double distance = 24) =>
        Append(motion, new SlideIn(from, Finite(distance, nameof(distance))));

    /// <summary>
    /// Calls <c>SlideOut</c>. The default distance is 24.
    /// </summary>
    public static Motion SlideOut(this Motion motion, SlideFrom to, double distance = 24) =>
        Append(motion, new SlideOut(to, Finite(distance, nameof(distance))));

    /// <summary>
    /// Calls <c>ScaleIn</c>. The default start is 0.85.
    /// </summary>
    public static Motion ScaleIn(this Motion motion, double from = 0.85) =>
        Append(motion, new ScaleIn(Finite(from, nameof(from))));

    /// <summary>
    /// Calls <c>ScaleOut</c>. The default end is 0.85.
    /// </summary>
    public static Motion ScaleOut(this Motion motion, double to = 0.85) =>
        Append(motion, new ScaleOut(Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Opacity</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion Opacity(this Motion motion, double to) =>
        Append(motion, new Opacity(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Opacity</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion Opacity(this Motion motion, double from, double to) =>
        Append(motion, new Opacity(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Translate</c> toward <paramref name="x"/> and <paramref name="y"/>.
    /// </summary>
    public static Motion Translate(this Motion motion, double x, double y) =>
        Append(motion, new Translate(null, null, Finite(x, nameof(x)), Finite(y, nameof(y))));

    /// <summary>
    /// Calls <c>Translate</c> from one point to another.
    /// </summary>
    public static Motion Translate(this Motion motion, double fromX, double fromY, double toX, double toY) =>
        Append(motion, new Translate(Finite(fromX, nameof(fromX)), Finite(fromY, nameof(fromY)), Finite(toX, nameof(toX)), Finite(toY, nameof(toY))));

    /// <summary>
    /// Calls <c>TranslateX</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion TranslateX(this Motion motion, double to) =>
        Append(motion, new TranslateX(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>TranslateX</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion TranslateX(this Motion motion, double from, double to) =>
        Append(motion, new TranslateX(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>TranslateY</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion TranslateY(this Motion motion, double to) =>
        Append(motion, new TranslateY(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>TranslateY</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion TranslateY(this Motion motion, double from, double to) =>
        Append(motion, new TranslateY(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>AnchorX</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion AnchorX(this Motion motion, double to) =>
        Append(motion, new AnchorX(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>AnchorX</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion AnchorX(this Motion motion, double from, double to) =>
        Append(motion, new AnchorX(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>AnchorY</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion AnchorY(this Motion motion, double to) =>
        Append(motion, new AnchorY(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>AnchorY</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion AnchorY(this Motion motion, double from, double to) =>
        Append(motion, new AnchorY(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Scale</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion Scale(this Motion motion, double to) =>
        Append(motion, new Scale(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Scale</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion Scale(this Motion motion, double from, double to) =>
        Append(motion, new Scale(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>ScaleX</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion ScaleX(this Motion motion, double to) =>
        Append(motion, new ScaleX(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>ScaleX</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion ScaleX(this Motion motion, double from, double to) =>
        Append(motion, new ScaleX(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>ScaleY</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion ScaleY(this Motion motion, double to) =>
        Append(motion, new ScaleY(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>ScaleY</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion ScaleY(this Motion motion, double from, double to) =>
        Append(motion, new ScaleY(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Rotate</c> toward <paramref name="toDegrees"/>.
    /// </summary>
    public static Motion Rotate(this Motion motion, double toDegrees) =>
        Append(motion, new Rotate(null, Finite(toDegrees, nameof(toDegrees))));

    /// <summary>
    /// Calls <c>Rotate</c> from <paramref name="fromDegrees"/> to <paramref name="toDegrees"/>.
    /// </summary>
    public static Motion Rotate(this Motion motion, double fromDegrees, double toDegrees) =>
        Append(motion, new Rotate(Finite(fromDegrees, nameof(fromDegrees)), Finite(toDegrees, nameof(toDegrees))));

    /// <summary>
    /// Calls <c>RotateX</c> toward <paramref name="toDegrees"/>.
    /// </summary>
    public static Motion RotateX(this Motion motion, double toDegrees) =>
        Append(motion, new RotateX(null, Finite(toDegrees, nameof(toDegrees))));

    /// <summary>
    /// Calls <c>RotateX</c> from <paramref name="fromDegrees"/> to <paramref name="toDegrees"/>.
    /// </summary>
    public static Motion RotateX(this Motion motion, double fromDegrees, double toDegrees) =>
        Append(motion, new RotateX(Finite(fromDegrees, nameof(fromDegrees)), Finite(toDegrees, nameof(toDegrees))));

    /// <summary>
    /// Calls <c>RotateY</c> toward <paramref name="toDegrees"/>.
    /// </summary>
    public static Motion RotateY(this Motion motion, double toDegrees) =>
        Append(motion, new RotateY(null, Finite(toDegrees, nameof(toDegrees))));

    /// <summary>
    /// Calls <c>RotateY</c> from <paramref name="fromDegrees"/> to <paramref name="toDegrees"/>.
    /// </summary>
    public static Motion RotateY(this Motion motion, double fromDegrees, double toDegrees) =>
        Append(motion, new RotateY(Finite(fromDegrees, nameof(fromDegrees)), Finite(toDegrees, nameof(toDegrees))));

    /// <summary>
    /// Calls <c>Perspective</c>.
    /// </summary>
    public static Motion Perspective(this Motion motion, double entry) =>
        Append(motion, new Perspective(Finite(entry, nameof(entry))));

    /// <summary>
    /// Calls <c>WithDuration</c>.
    /// </summary>
    public static Motion WithDuration(this Motion motion, uint milliseconds) =>
        Append(motion, new WithDuration(milliseconds));

    /// <summary>
    /// Calls <c>WithDelay</c>.
    /// </summary>
    public static Motion WithDelay(this Motion motion, uint milliseconds) =>
        Append(motion, new WithDelay(milliseconds));

    /// <summary>
    /// Calls <c>WithEasing</c> with a built-in curve name such as <c>cubicOut</c>.
    /// </summary>
    public static Motion WithEasing(this Motion motion, string easing)
    {
        ArgumentException.ThrowIfNullOrEmpty(easing);
        return EasingNames.Is(easing)
            ? Append(motion, new WithEasing(easing))
            : throw new ArgumentException($"No easing is named '{easing}'.", nameof(easing));
    }

    /// <summary>
    /// Calls <c>WithEasing</c> with <c>MotionCurve.CubicBezier</c>.
    /// </summary>
    public static Motion WithEasing(this Motion motion, double x1, double y1, double x2, double y2) =>
        Append(motion, new CubicBezier(Finite(x1, nameof(x1)), Finite(y1, nameof(y1)), Finite(x2, nameof(x2)), Finite(y2, nameof(y2))));

    /// <summary>
    /// Calls <c>WithRate</c>.
    /// </summary>
    public static Motion WithRate(this Motion motion, double rate) =>
        Append(motion, new WithRate(Finite(rate, nameof(rate))));

    /// <summary>
    /// Calls <c>WithReduceMotion</c>.
    /// </summary>
    public static Motion WithReduceMotion(this Motion motion, bool enabled) =>
        Append(motion, new WithReduceMotion(enabled));

    /// <summary>
    /// Calls <c>Repeat</c>.
    /// </summary>
    public static Motion Repeat(this Motion motion, int count) => Append(motion, new Repeat(count));

    /// <summary>
    /// Calls <c>Yoyo</c>.
    /// </summary>
    public static Motion Yoyo(this Motion motion, bool enabled = true) => Append(motion, new Yoyo(enabled));

    /// <summary>
    /// Calls <c>Stagger</c>. The delay applies when more than one view is bound to this recipe.
    /// A grid sets both <paramref name="columns"/> and <paramref name="rows"/>.
    /// </summary>
    public static Motion Stagger(this Motion motion, uint stepMilliseconds, StaggerFrom from = StaggerFrom.Start, int? columns = null, int? rows = null)
    {
        Grid(columns, rows);
        return Append(motion, new Stagger(stepMilliseconds, from, columns, rows));
    }

    /// <summary>
    /// Calls <c>Then</c>. <paramref name="target"/> is the bind index. <paramref name="id"/> names the beat.
    /// </summary>
    public static Motion Then(this Motion motion, Motion next, string? id = null, int? target = null, int offset = 0)
    {
        ArgumentNullException.ThrowIfNull(next);
        return target is < 0
            ? throw new ArgumentOutOfRangeException(nameof(target))
            : Append(motion, new Then(next, Blank(id, nameof(id)), null, offset, target));
    }

    /// <summary>
    /// Calls <c>Then</c>. <paramref name="target"/> is the bound view name. <c>Then(motion, "box")</c> sets the beat id.
    /// </summary>
    [OverloadResolutionPriority(-1)]
    public static Motion Then(this Motion motion, Motion next, string? id = null, string? target = null, int offset = 0)
    {
        ArgumentNullException.ThrowIfNull(next);
        return Append(motion, new Then(next, Blank(id, nameof(id)), Blank(target, nameof(target)), offset, null));
    }

    /// <summary>
    /// Calls <c>Add</c>. <paramref name="target"/> is the bind index. <paramref name="at"/> is milliseconds from the start.
    /// </summary>
    public static Motion Add(this Motion motion, Motion child, uint at = 0, string? id = null, int? target = null)
    {
        ArgumentNullException.ThrowIfNull(child);
        return target is < 0
            ? throw new ArgumentOutOfRangeException(nameof(target))
            : Append(motion, new Add(child, at, Blank(id, nameof(id)), null, target));
    }

    /// <summary>
    /// Calls <c>Add</c> on the view named <paramref name="target"/>.
    /// </summary>
    [OverloadResolutionPriority(-1)]
    public static Motion Add(this Motion motion, Motion child, uint at = 0, string? id = null, string? target = null)
    {
        ArgumentNullException.ThrowIfNull(child);
        return Append(motion, new Add(child, at, Blank(id, nameof(id)), Blank(target, nameof(target)), null));
    }

    /// <summary>
    /// Calls <c>And</c>.
    /// </summary>
    public static Motion And(this Motion motion, Motion other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Append(motion, new And(other));
    }

    /// <summary>
    /// Calls <c>WithSpring</c>.
    /// </summary>
    public static Motion WithSpring(this Motion motion, Spring spring, double velocity = 0) =>
        Append(motion, new WithSpring(Check(spring), Finite(velocity, nameof(velocity))));

    /// <summary>
    /// Calls <c>Settle</c>.
    /// </summary>
    public static Motion Settle(this Motion motion, Spring spring, double velocity = 0) =>
        Append(motion, new Settle(Check(spring), Finite(velocity, nameof(velocity))));

    /// <summary>
    /// Calls <c>WithPose</c>.
    /// </summary>
    public static Motion WithPose(this Motion motion) => Append(motion, new WithPose());

    /// <summary>
    /// Calls <c>FromPlace</c>.
    /// </summary>
    public static Motion FromPlace(this Motion motion) => Append(motion, new FromPlace());

    /// <summary>
    /// Calls <c>WithColorSpace</c>.
    /// </summary>
    public static Motion WithColorSpace(this Motion motion, ColorSpace colorSpace) =>
        Append(motion, new WithColorSpace(colorSpace));

    /// <summary>
    /// Calls <c>Path</c> with an SVG path string. <paramref name="from"/> and <paramref name="to"/> are fractions of the drawn length.
    /// </summary>
    public static Motion Path(this Motion motion, string data, double from = 0, double to = 1, bool orient = false)
    {
        ArgumentNullException.ThrowIfNull(data);
        return Append(motion, new Path(data, Finite(from, nameof(from)), Finite(to, nameof(to)), orient));
    }

    /// <summary>
    /// Calls <c>BackgroundColor</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion BackgroundColor(this Motion motion, string to) =>
        Append(motion, new BackgroundColor(null, Color(to)));

    /// <summary>
    /// Calls <c>BackgroundColor</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion BackgroundColor(this Motion motion, string from, string to) =>
        Append(motion, new BackgroundColor(Color(from), Color(to)));

    /// <summary>
    /// Calls <c>BackgroundColor</c> with color stops.
    /// </summary>
    public static Motion BackgroundColor(this Motion motion, Func<KeyframeBuilder<string>, KeyframeBuilder<string>> frames) =>
        PaintFrames(motion, frames);

    /// <summary>
    /// Calls <c>Opacity</c> with stops.
    /// </summary>
    public static Motion Opacity(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "opacity", frames);

    /// <summary>
    /// Calls <c>TranslateX</c> with stops.
    /// </summary>
    public static Motion TranslateX(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "translateX", frames);

    /// <summary>
    /// Calls <c>TranslateY</c> with stops.
    /// </summary>
    public static Motion TranslateY(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "translateY", frames);

    /// <summary>
    /// Calls <c>AnchorX</c> with stops.
    /// </summary>
    public static Motion AnchorX(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "anchorX", frames);

    /// <summary>
    /// Calls <c>AnchorY</c> with stops.
    /// </summary>
    public static Motion AnchorY(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "anchorY", frames);

    /// <summary>
    /// Calls <c>Scale</c> with stops.
    /// </summary>
    public static Motion Scale(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "scale", frames);

    /// <summary>
    /// Calls <c>ScaleX</c> with stops.
    /// </summary>
    public static Motion ScaleX(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "scaleX", frames);

    /// <summary>
    /// Calls <c>ScaleY</c> with stops.
    /// </summary>
    public static Motion ScaleY(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "scaleY", frames);

    /// <summary>
    /// Calls <c>Rotate</c> with stops.
    /// </summary>
    public static Motion Rotate(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "rotate", frames);

    /// <summary>
    /// Calls <c>RotateX</c> with stops.
    /// </summary>
    public static Motion RotateX(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "rotateX", frames);

    /// <summary>
    /// Calls <c>RotateY</c> with stops.
    /// </summary>
    public static Motion RotateY(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "rotateY", frames);

    /// <summary>
    /// Calls <c>Width</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion Width(this Motion motion, double to) =>
        Append(motion, new Width(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Width</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion Width(this Motion motion, double from, double to) =>
        Append(motion, new Width(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Width</c> with stops.
    /// </summary>
    public static Motion Width(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "width", frames);

    /// <summary>
    /// Calls <c>Height</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion Height(this Motion motion, double to) =>
        Append(motion, new Height(null, Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Height</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion Height(this Motion motion, double from, double to) =>
        Append(motion, new Height(Finite(from, nameof(from)), Finite(to, nameof(to))));

    /// <summary>
    /// Calls <c>Height</c> with stops.
    /// </summary>
    public static Motion Height(this Motion motion, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames) =>
        DoubleFrames(motion, "height", frames);

    /// <summary>
    /// Calls <c>WidthToContent</c>.
    /// </summary>
    public static Motion WidthToContent(this Motion motion, double from) =>
        Append(motion, new WidthToContent(Finite(from, nameof(from))));

    /// <summary>
    /// Calls <c>HeightToContent</c>.
    /// </summary>
    public static Motion HeightToContent(this Motion motion, double from) =>
        Append(motion, new HeightToContent(Finite(from, nameof(from))));

    /// <summary>
    /// Calls <c>CornerRadius</c> toward a uniform radius.
    /// </summary>
    public static Motion CornerRadius(this Motion motion, double to) =>
        Append(motion, new CornerRadius(null, Radius.Uniform(Finite(to, nameof(to)))));

    /// <summary>
    /// Calls <c>CornerRadius</c> from one uniform radius to another.
    /// </summary>
    public static Motion CornerRadius(this Motion motion, double from, double to) =>
        Append(motion, new CornerRadius(Radius.Uniform(Finite(from, nameof(from))), Radius.Uniform(Finite(to, nameof(to)))));

    /// <summary>
    /// Calls <c>CornerRadius</c> toward four corners.
    /// </summary>
    public static Motion CornerRadius(this Motion motion, double topLeft, double topRight, double bottomLeft, double bottomRight) =>
        Append(motion, new CornerRadius(null, new Radius(Finite(topLeft, nameof(topLeft)), Finite(topRight, nameof(topRight)), Finite(bottomLeft, nameof(bottomLeft)), Finite(bottomRight, nameof(bottomRight)))));

    /// <summary>
    /// Calls <c>CornerRadius</c> toward <paramref name="to"/>.
    /// </summary>
    public static Motion CornerRadius(this Motion motion, Radius to) =>
        Append(motion, new CornerRadius(null, Check(to)));

    /// <summary>
    /// Calls <c>CornerRadius</c> from <paramref name="from"/> to <paramref name="to"/>.
    /// </summary>
    public static Motion CornerRadius(this Motion motion, Radius from, Radius to) =>
        Append(motion, new CornerRadius(Check(from), Check(to)));

    /// <summary>
    /// Calls <c>CornerRadius</c> with stops.
    /// </summary>
    public static Motion CornerRadius(this Motion motion, Func<KeyframeBuilder<Radius>, KeyframeBuilder<Radius>> frames) =>
        CornerFrames(motion, frames);

    /// <summary>
    /// Calls <c>Keyframes</c>. An empty list leaves the recipe unchanged.
    /// </summary>
    public static Motion Keyframes(this Motion motion, params (double At, Func<Motion, Motion> Set)[] frames)
    {
        ArgumentNullException.ThrowIfNull(motion);
        if (frames is null || frames.Length == 0)
        {
            return motion;
        }

        var list = new Keyframe[frames.Length];
        for (var index = 0; index < frames.Length; index++)
        {
            var (at, set) = frames[index];
            if (set is null)
            {
                throw new ArgumentNullException(nameof(frames));
            }

            var shot = set(new Motion(null, [])) ?? throw new ArgumentNullException(nameof(frames));
            if (shot.Timeline is not null)
            {
                throw new ArgumentException("A keyframe is a recipe, not a timeline.", nameof(frames));
            }

            list[index] = new Keyframe(Finite(at, nameof(frames)), shot.Steps);
        }

        return Append(motion, new Keyframes(list));
    }

    /// <summary>
    /// Appends <paramref name="motions"/> to <paramref name="node"/>.
    /// Call this on the instance the document stores. A later <c>with</c>, including a page title, returns a new instance and leaves these motions behind.
    /// An empty call changes nothing.
    /// </summary>
    public static ComponentNode Motion(this ComponentNode node, params Motion[] motions)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(motions);
        if (motions.Length == 0)
        {
            return node;
        }

        for (var index = 0; index < motions.Length; index++)
        {
            if (motions[index] is null)
            {
                throw new ArgumentNullException(nameof(motions));
            }
        }

        MotionTable.Add(node, motions);
        return node;
    }

    /// <summary>
    /// The motions appended to <paramref name="node"/>.
    /// </summary>
    public static IReadOnlyList<Motion> Motions(this ComponentNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return MotionTable.Get(node);
    }

    /// <summary>
    /// Taps call <c>Forward</c> on the player named <paramref name="id"/>.
    /// Call this last. A later <c>with</c> drops it. The tap does nothing until that player exists.
    /// A finished player ignores another forward until <c>Reset</c>.
    /// </summary>
    public static ComponentNode Forward(this ComponentNode node, string id) => Call(node, "forward", id);

    /// <summary>
    /// Taps call <c>Reverse</c> on the player named <paramref name="id"/>. Call this last.
    /// </summary>
    public static ComponentNode Reverse(this ComponentNode node, string id) => Call(node, "reverse", id);

    /// <summary>
    /// Taps call <c>Pause</c> on the player named <paramref name="id"/>. Call this last.
    /// </summary>
    public static ComponentNode Pause(this ComponentNode node, string id) => Call(node, "pause", id);

    /// <summary>
    /// Taps call <c>Reset</c> on the player named <paramref name="id"/>. Call this last.
    /// </summary>
    public static ComponentNode Reset(this ComponentNode node, string id) => Call(node, "reset", id);

    /// <summary>
    /// Taps call <c>Resume</c> on the player named <paramref name="id"/>. Call this last.
    /// </summary>
    public static ComponentNode Resume(this ComponentNode node, string id) => Call(node, "resume", id);

    /// <summary>
    /// The player call on <paramref name="node"/>, or null when it has none.
    /// </summary>
    public static PlayerCall? Player(this ComponentNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return PlayerTable.Get(node);
    }

    /// <summary>
    /// Writes <paramref name="node"/>, including its <c>motions</c> array.
    /// </summary>
    public static string Write(ComponentNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return MotionJson.Write(node);
    }

    /// <summary>
    /// Writes <paramref name="document"/>, including the <c>motions</c> arrays on its nodes. <c>version</c> is the ordinal SHA-256 of that JSON.
    /// </summary>
    public static string Write(ForgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return MotionJson.Write(document);
    }

    /// <summary>
    /// Reads a component and its <c>motions</c> array. An unknown call throws <see cref="JsonException"/>.
    /// </summary>
    public static ComponentNode Read(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return MotionJson.Read(json);
    }

    /// <summary>
    /// Reads a document and the <c>motions</c> arrays on its nodes.
    /// Expressions are not lowered. The motion client parses the JSON that <c>Forge.Render</c> draws.
    /// </summary>
    public static ForgeDocument ReadDocument(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return MotionJson.ReadDocument(json);
    }

    private static PlayerCall Named(Motion player, string method)
    {
        ArgumentNullException.ThrowIfNull(player);
        return string.IsNullOrEmpty(player.Id)
            ? throw new ArgumentException("The player has no name.", nameof(player))
            : new PlayerCall(method, player.Id);
    }

    private static ComponentNode Call(ComponentNode node, string method, string id)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentException.ThrowIfNullOrEmpty(id);
        if (!PlayerCall.Known(method))
        {
            throw new ArgumentException($"Motion has an unknown player call '{method}'.", nameof(method));
        }

        PlayerTable.Set(node, new PlayerCall(method, id));
        return node;
    }

    private static Motion Append(Motion motion, Step step)
    {
        ArgumentNullException.ThrowIfNull(motion);
        return motion.Append(step);
    }

    private static double Finite(double value, string name) =>
        double.IsFinite(value) ? value : throw new ArgumentOutOfRangeException(name);

    private static string? Blank(string? value, string name) =>
        value is null || value.Length > 0
            ? value
            : throw new ArgumentException($"{name} is empty.", name);

    private static void Grid(int? columns, int? rows)
    {
        if (columns is null && rows is null)
        {
            return;
        }

        if (columns is null or < 1 || rows is null or < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(columns), "A stagger grid needs columns and rows.");
        }
    }

    private static Motion Open(
        uint? duration,
        string? easing,
        CubicBezier? curve,
        uint delay,
        int repeat,
        bool yoyo,
        double rate,
        bool? reduceMotion,
        Stagger? stagger,
        ColorSpace colorSpace,
        double? perspective,
        Spring? spring,
        double springVelocity,
        bool pose)
    {
        if (perspective is double entry)
        {
            _ = Finite(entry, nameof(perspective));
        }

        _ = Finite(rate, nameof(rate));
        _ = Finite(springVelocity, nameof(springVelocity));
        if (spring is Spring value)
        {
            _ = Check(value);
        }

        if (stagger is not null)
        {
            Grid(stagger.Columns, stagger.Rows);
        }

        var timeline = new Timeline(duration, easing, curve, delay, repeat, yoyo, rate, reduceMotion, stagger, colorSpace, perspective, spring, springVelocity, pose, null, null);
        return new Motion(null, [], timeline);
    }

    private static Motion DoubleFrames(Motion motion, string call, Func<KeyframeBuilder<double>, KeyframeBuilder<double>> frames)
    {
        ArgumentNullException.ThrowIfNull(frames);
        var built = frames(new KeyframeBuilder<double>()) ?? throw new ArgumentNullException(nameof(frames));
        return Append(motion, new Frames(call, [.. built.Stops]));
    }

    private static Motion PaintFrames(Motion motion, Func<KeyframeBuilder<string>, KeyframeBuilder<string>> frames)
    {
        ArgumentNullException.ThrowIfNull(frames);
        var built = frames(new KeyframeBuilder<string>()) ?? throw new ArgumentNullException(nameof(frames));
        return Append(motion, new ColorFrames([.. built.Stops]));
    }

    private static Motion CornerFrames(Motion motion, Func<KeyframeBuilder<Radius>, KeyframeBuilder<Radius>> frames)
    {
        ArgumentNullException.ThrowIfNull(frames);
        var built = frames(new KeyframeBuilder<Radius>()) ?? throw new ArgumentNullException(nameof(frames));
        return Append(motion, new RadiusFrames([.. built.Stops]));
    }

    private static Spring Check(Spring spring)
    {
        _ = Finite(spring.Stiffness, nameof(spring));
        _ = Finite(spring.Damping, nameof(spring));
        _ = Finite(spring.Mass, nameof(spring));
        return spring;
    }

    private static Radius Check(Radius radius)
    {
        _ = Finite(radius.TopLeft, nameof(radius));
        _ = Finite(radius.TopRight, nameof(radius));
        _ = Finite(radius.BottomLeft, nameof(radius));
        _ = Finite(radius.BottomRight, nameof(radius));
        return radius;
    }

    private static string Color(string text)
    {
        ArgumentException.ThrowIfNullOrEmpty(text);
        return text;
    }
}
