using DSL = ReactorForge.Motion.DSL;
using MotionRecipe = Reactor.Motion.Motion;

namespace ReactorForge.Motion;

/// <summary>
/// Replays a document recipe through <c>Motion.Define</c> or <c>Motion.Timeline</c>.
/// </summary>
internal static class Recipe
{
    internal static MotionRecipe Build(DSL.Motion motion)
    {
        ArgumentNullException.ThrowIfNull(motion);
        var recipe = motion.Timeline is { } timeline ? Open(timeline) : MotionRecipe.None;
        return Apply(recipe, motion.Steps);
    }

    private static MotionRecipe Open(DSL.Timeline timeline) =>
        timeline.Beat is { } beat ? OpenBeat(timeline, beat) : OpenEmpty(timeline);

    private static MotionRecipe OpenBeat(DSL.Timeline timeline, DSL.Motion beat) =>
        beat.Timeline is not null || !Plain(timeline)
            ? throw new InvalidOperationException("The first beat of a timeline takes an id. Duration and the other defaults are later calls.")
            : MotionRecipe.Timeline(recipe => Apply(recipe, beat.Steps), timeline.Id);

    private static MotionRecipe OpenEmpty(DSL.Timeline timeline) =>
        timeline.Id is not null
            ? throw new InvalidOperationException("An empty timeline has no beat id.")
            : MotionRecipe.Timeline(
                timeline.Duration,
                Easing(timeline.Easing, timeline.Curve),
                timeline.Delay,
                timeline.Repeat,
                timeline.Yoyo,
                timeline.Rate,
                timeline.ReduceMotion,
                StaggerOf(timeline.Stagger),
                Space(timeline.ColorSpace),
                timeline.Perspective,
                timeline.Spring is { } spring ? SpringOf(spring) : null,
                timeline.SpringVelocity,
                timeline.Pose);

    private static bool Plain(DSL.Timeline timeline) =>
        timeline.Duration is null &&
        timeline.Easing is null &&
        timeline.Curve is null &&
        timeline.Delay == 0 &&
        timeline.Repeat == 1 &&
        !timeline.Yoyo &&
        timeline.Rate == 1 &&
        timeline.ReduceMotion is null &&
        timeline.Stagger is null &&
        timeline.ColorSpace == DSL.ColorSpace.Hsv &&
        timeline.Perspective is null &&
        timeline.Spring is null &&
        timeline.SpringVelocity == 0 &&
        !timeline.Pose;

    private static MotionRecipe Apply(MotionRecipe recipe, IReadOnlyList<DSL.Step> steps)
    {
        foreach (var step in steps)
        {
            recipe = Apply(recipe, step);
        }

        return recipe;
    }

    private static MotionRecipe Apply(MotionRecipe recipe, DSL.Step step) => step switch
    {
        DSL.FadeIn or DSL.FadeOut or DSL.SlideIn
            or DSL.SlideOut or DSL.ScaleIn or DSL.ScaleOut
            or DSL.Perspective or DSL.Opacity or DSL.Translate
            or DSL.TranslateX or DSL.TranslateY or DSL.AnchorX or DSL.AnchorY
            or DSL.Scale or DSL.ScaleX or DSL.ScaleY
            or DSL.Rotate or DSL.RotateX or DSL.RotateY or DSL.Frames
            => ApplyTrack(recipe, step),
        DSL.WithDuration or DSL.WithDelay or DSL.WithEasing
            or DSL.CubicBezier or DSL.WithRate or DSL.WithReduceMotion
            or DSL.Repeat or DSL.Yoyo or DSL.Stagger
            or DSL.WithSpring or DSL.Settle or DSL.WithPose
            or DSL.FromPlace or DSL.WithColorSpace
            => ApplyTiming(recipe, step),
        DSL.Then or DSL.Add or DSL.And or DSL.Keyframes
            => ApplySequence(recipe, step),
        DSL.Path or DSL.BackgroundColor or DSL.ColorFrames
            or DSL.Width or DSL.Height or DSL.WidthToContent
            or DSL.HeightToContent or DSL.CornerRadius or DSL.RadiusFrames
            => ApplyPaint(recipe, step),
        _ => throw new InvalidOperationException("Motion has an unknown call."),
    };

    private static MotionRecipe ApplyTrack(MotionRecipe recipe, DSL.Step step) => step switch
    {
        DSL.FadeIn => recipe.FadeIn(),
        DSL.FadeOut => recipe.FadeOut(),
        DSL.SlideIn slide => recipe.SlideIn(Edge(slide.From), slide.Distance),
        DSL.SlideOut slide => recipe.SlideOut(Edge(slide.To), slide.Distance),
        DSL.ScaleIn scale => recipe.ScaleIn(scale.From),
        DSL.ScaleOut scale => recipe.ScaleOut(scale.To),
        DSL.Opacity opacity => opacity.From is double from ? recipe.Opacity(from, opacity.To) : recipe.Opacity(opacity.To),
        DSL.Translate move => move.FromX is double fromX && move.FromY is double fromY
            ? recipe.Translate(fromX, fromY, move.X, move.Y)
            : recipe.Translate(move.X, move.Y),
        DSL.TranslateX axis => axis.From is double from ? recipe.TranslateX(from, axis.To) : recipe.TranslateX(axis.To),
        DSL.TranslateY axis => axis.From is double from ? recipe.TranslateY(from, axis.To) : recipe.TranslateY(axis.To),
        DSL.AnchorX axis => axis.From is double from ? recipe.AnchorX(from, axis.To) : recipe.AnchorX(axis.To),
        DSL.AnchorY axis => axis.From is double from ? recipe.AnchorY(from, axis.To) : recipe.AnchorY(axis.To),
        DSL.Scale axis => axis.From is double from ? recipe.Scale(from, axis.To) : recipe.Scale(axis.To),
        DSL.ScaleX axis => axis.From is double from ? recipe.ScaleX(from, axis.To) : recipe.ScaleX(axis.To),
        DSL.ScaleY axis => axis.From is double from ? recipe.ScaleY(from, axis.To) : recipe.ScaleY(axis.To),
        DSL.Rotate axis => axis.From is double from ? recipe.Rotate(from, axis.To) : recipe.Rotate(axis.To),
        DSL.RotateX axis => axis.From is double from ? recipe.RotateX(from, axis.To) : recipe.RotateX(axis.To),
        DSL.RotateY axis => axis.From is double from ? recipe.RotateY(from, axis.To) : recipe.RotateY(axis.To),
        DSL.Perspective perspective => recipe.Perspective(perspective.Entry),
        DSL.Frames frames => ApplyFrames(recipe, frames.Call, frames.Stops),
        _ => throw new InvalidOperationException("Motion has an unknown call."),
    };

    private static MotionRecipe ApplyTiming(MotionRecipe recipe, DSL.Step step) => step switch
    {
        DSL.WithDuration duration => recipe.WithDuration(duration.Milliseconds),
        DSL.WithDelay delay => recipe.WithDelay(delay.Milliseconds),
        DSL.WithEasing easing => recipe.WithEasing(Curve(easing.Name)),
        DSL.CubicBezier curve => recipe.WithEasing(Reactor.Motion.MotionCurve.CubicBezier(curve.X1, curve.Y1, curve.X2, curve.Y2)),
        DSL.WithRate rate => recipe.WithRate(rate.Rate),
        DSL.WithReduceMotion reduce => recipe.WithReduceMotion(reduce.Enabled),
        DSL.Repeat repeat => recipe.Repeat(repeat.Count),
        DSL.Yoyo yoyo => recipe.Yoyo(yoyo.Enabled),
        DSL.Stagger stagger => recipe.Stagger(stagger.StepMilliseconds, Origin(stagger.From), Grid(stagger.Columns, stagger.Rows)),
        DSL.WithSpring spring => recipe.WithSpring(SpringOf(spring.Spring), spring.Velocity),
        DSL.Settle settle => recipe.Settle(SpringOf(settle.Spring), settle.Velocity),
        DSL.WithPose => recipe.WithPose(),
        DSL.FromPlace => recipe.FromPlace(),
        DSL.WithColorSpace space => recipe.WithColorSpace(Space(space.Space)),
        _ => throw new InvalidOperationException("Motion has an unknown call."),
    };

    private static MotionRecipe ApplySequence(MotionRecipe recipe, DSL.Step step) => step switch
    {
        DSL.Then then => Then(recipe, then),
        DSL.Add add => Add(recipe, add),
        DSL.And merge => recipe.And(Build(merge.Other)),
        DSL.Keyframes frames => Whole(recipe, frames.Frames),
        _ => throw new InvalidOperationException("Motion has an unknown call."),
    };

    private static MotionRecipe Then(MotionRecipe recipe, DSL.Then then) => then.Index is int index
        ? recipe.Then(Build(then.Next), id: then.Id, target: index, offset: then.Offset)
        : recipe.Then(Build(then.Next), id: then.Id, target: then.Target, offset: then.Offset);

    private static MotionRecipe Add(MotionRecipe recipe, DSL.Add add) => add.Index is int index
        ? recipe.Add(Build(add.Child), at: add.At, id: add.Id, target: index)
        : recipe.Add(Build(add.Child), at: add.At, id: add.Id, target: add.Target);

    private static MotionRecipe ApplyPaint(MotionRecipe recipe, DSL.Step step) => step switch
    {
        DSL.Path path => recipe.Path(path.Data, path.From, path.To, path.Orient),
        DSL.BackgroundColor color => color.From is string from
            ? recipe.BackgroundColor(Paint(from), Paint(color.To))
            : recipe.BackgroundColor(Paint(color.To)),
        DSL.ColorFrames colors => ColorStops(recipe, colors.Stops),
        DSL.Width width => width.From is double from ? recipe.Width(from, width.To) : recipe.Width(width.To),
        DSL.Height height => height.From is double from ? recipe.Height(from, height.To) : recipe.Height(height.To),
        DSL.WidthToContent width => recipe.WidthToContent(width.From),
        DSL.HeightToContent height => recipe.HeightToContent(height.From),
        DSL.CornerRadius radius => radius.From is DSL.Radius from
            ? recipe.CornerRadius(Corners(from), Corners(radius.To))
            : recipe.CornerRadius(Corners(radius.To)),
        DSL.RadiusFrames radii => RadiusStops(recipe, radii.Stops),
        _ => throw new InvalidOperationException("Motion has an unknown call."),
    };

    private static MotionRecipe ApplyFrames(MotionRecipe recipe, string call, IReadOnlyList<DSL.KeyframeStop<double>> stops) => call switch
    {
        "opacity" => recipe.Opacity(builder => Numbers(builder, stops)),
        "translateX" => recipe.TranslateX(builder => Numbers(builder, stops)),
        "translateY" => recipe.TranslateY(builder => Numbers(builder, stops)),
        "anchorX" => recipe.AnchorX(builder => Numbers(builder, stops)),
        "anchorY" => recipe.AnchorY(builder => Numbers(builder, stops)),
        "scale" => recipe.Scale(builder => Numbers(builder, stops)),
        "scaleX" => recipe.ScaleX(builder => Numbers(builder, stops)),
        "scaleY" => recipe.ScaleY(builder => Numbers(builder, stops)),
        "rotate" => recipe.Rotate(builder => Numbers(builder, stops)),
        "rotateX" => recipe.RotateX(builder => Numbers(builder, stops)),
        "rotateY" => recipe.RotateY(builder => Numbers(builder, stops)),
        "width" => recipe.Width(builder => Numbers(builder, stops)),
        "height" => recipe.Height(builder => Numbers(builder, stops)),
        _ => throw new InvalidOperationException($"Motion has an unknown call '{call}'."),
    };

    private static Reactor.Motion.KeyframeBuilder<double> Numbers(Reactor.Motion.KeyframeBuilder<double> builder, IReadOnlyList<DSL.KeyframeStop<double>> stops)
    {
        for (var index = 0; index < stops.Count; index++)
        {
            var stop = stops[index];
            builder = builder.At(stop.At, stop.Value, Easing(stop.Easing, stop.Curve));
        }

        return builder;
    }

    private static MotionRecipe ColorStops(MotionRecipe recipe, IReadOnlyList<DSL.KeyframeStop<string>> stops) =>
        recipe.BackgroundColor(builder =>
        {
            for (var index = 0; index < stops.Count; index++)
            {
                var stop = stops[index];
                builder = builder.At(stop.At, Paint(stop.Value), Easing(stop.Easing, stop.Curve));
            }

            return builder;
        });

    private static MotionRecipe RadiusStops(MotionRecipe recipe, IReadOnlyList<DSL.KeyframeStop<DSL.Radius>> stops) =>
        recipe.CornerRadius(builder =>
        {
            for (var index = 0; index < stops.Count; index++)
            {
                var stop = stops[index];
                builder = builder.At(stop.At, Corners(stop.Value), Easing(stop.Easing, stop.Curve));
            }

            return builder;
        });

    private static MotionRecipe Whole(MotionRecipe recipe, IReadOnlyList<DSL.Keyframe> frames)
    {
        var sets = new (double At, Func<MotionRecipe, MotionRecipe> Set)[frames.Count];
        for (var index = 0; index < frames.Count; index++)
        {
            var frame = frames[index];
            sets[index] = (frame.At, motion => Apply(motion, frame.Steps));
        }

        return recipe.Keyframes(sets);
    }

    private static Reactor.Motion.Stagger? StaggerOf(DSL.Stagger? stagger) =>
        stagger is null
            ? null
            : new Reactor.Motion.Stagger(stagger.StepMilliseconds, Origin(stagger.From), Grid(stagger.Columns, stagger.Rows));

    private static Reactor.Motion.Spring SpringOf(DSL.Spring spring) => new(spring.Stiffness, spring.Damping, spring.Mass);

    private static Reactor.Motion.ColorSpace Space(DSL.ColorSpace space) => space switch
    {
        DSL.ColorSpace.Hsv => Reactor.Motion.ColorSpace.Hsv,
        DSL.ColorSpace.Rgb => Reactor.Motion.ColorSpace.Rgb,
        _ => throw new InvalidOperationException($"No color space is named '{space}'."),
    };

    private static Microsoft.Maui.CornerRadius Corners(DSL.Radius radius) =>
        new(radius.TopLeft, radius.TopRight, radius.BottomLeft, radius.BottomRight);

    private static Microsoft.Maui.Graphics.Color Paint(string text) =>
        Microsoft.Maui.Graphics.Color.TryParse(text, out var color)
            ? color
            : throw new InvalidOperationException($"'{text}' is not a color.");

    private static Microsoft.Maui.Easing? Easing(string? name, DSL.CubicBezier? curve) =>
        curve is not null ? Reactor.Motion.MotionCurve.CubicBezier(curve.X1, curve.Y1, curve.X2, curve.Y2) :
        name is null ? null :
        Curve(name);

    private static Reactor.Motion.SlideFrom Edge(DSL.SlideFrom edge) => edge switch
    {
        DSL.SlideFrom.Left => Reactor.Motion.SlideFrom.Left,
        DSL.SlideFrom.Right => Reactor.Motion.SlideFrom.Right,
        DSL.SlideFrom.Top => Reactor.Motion.SlideFrom.Top,
        DSL.SlideFrom.Bottom => Reactor.Motion.SlideFrom.Bottom,
        _ => throw new InvalidOperationException($"No slide edge is named '{edge}'."),
    };

    private static Reactor.Motion.StaggerFrom Origin(DSL.StaggerFrom from) => from switch
    {
        DSL.StaggerFrom.Start => Reactor.Motion.StaggerFrom.Start,
        DSL.StaggerFrom.Center => Reactor.Motion.StaggerFrom.Center,
        DSL.StaggerFrom.End => Reactor.Motion.StaggerFrom.End,
        _ => throw new InvalidOperationException($"No stagger origin is named '{from}'."),
    };

    private static (int Columns, int Rows)? Grid(int? columns, int? rows) =>
        columns is int column && rows is int row ? (column, row) : null;

    private static Microsoft.Maui.Easing Curve(string name) => name switch
    {
        "linear" => Microsoft.Maui.Easing.Linear,
        "sinIn" => Microsoft.Maui.Easing.SinIn,
        "sinOut" => Microsoft.Maui.Easing.SinOut,
        "sinInOut" => Microsoft.Maui.Easing.SinInOut,
        "cubicIn" => Microsoft.Maui.Easing.CubicIn,
        "cubicOut" => Microsoft.Maui.Easing.CubicOut,
        "cubicInOut" => Microsoft.Maui.Easing.CubicInOut,
        "bounceIn" => Microsoft.Maui.Easing.BounceIn,
        "bounceOut" => Microsoft.Maui.Easing.BounceOut,
        "springIn" => Microsoft.Maui.Easing.SpringIn,
        "springOut" => Microsoft.Maui.Easing.SpringOut,
        _ => throw new InvalidOperationException($"No easing is named '{name}'."),
    };
}
