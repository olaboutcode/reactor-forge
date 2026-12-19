namespace ClientApp.Components.Motion;

/// <summary>
/// The motion recipes. Each row opens a page that keeps that recipe's <c>MotionPlayer</c>.
/// </summary>
internal sealed class MotionHome : Component
{
    static readonly Color Ink = Color.FromArgb("#1C1C1E");

    static readonly Color Muted = Color.FromArgb("#8E8E93");

    public override VisualNode Render()
    {
        var ink = Theme.IsDarkTheme ? Colors.White : Ink;
        return ContentPage(
            Grid("auto,*", "*",
                NavigationBar.BackNavigation("Motion").GridRow(0),
                ScrollView(List(ink)).VerticalScrollBarVisibility(ScrollBarVisibility.Never).VFill().GridRow(1)
            )
        )
        .HideNavigationBar();
    }

    private static MauiReactor.VStack List(Color ink) =>
        VStack(
            Section("Fade"),
            Row("Fade in", () => PageNavigation.Push<FadeInExample>(), ink),
            Row("Fade out", () => PageNavigation.Push<FadeOutExample>(), ink),
            Section("Slide"),
            Row("Slide in", () => PageNavigation.Push<SlideInExample>(), ink),
            Row("Slide out", () => PageNavigation.Push<SlideOutExample>(), ink),
            Section("Scale"),
            Row("Scale in", () => PageNavigation.Push<ScaleInExample>(), ink),
            Row("Scale out", () => PageNavigation.Push<ScaleOutExample>(), ink),
            Move(ink),
            Easing(ink),
            Section("Repeat"),
            Row("Repeat", () => PageNavigation.Push<RepeatExample>(), ink),
            Section("Timeline"),
            Row("Timeline", () => PageNavigation.Push<TimelineExample>(), ink),
            Row("First beat", () => PageNavigation.Push<FirstBeatExample>(), ink),
            Spring(ink),
            Paint(ink),
            Measure(ink),
            Corners(ink),
            Section("Path"),
            Row("Path", () => PageNavigation.Push<PathExample>(), ink),
            Frames(ink),
            Place(ink),
            Section("Player"),
            Row("On bind", () => PageNavigation.Push<OnBindExample>(), ink))
        .Spacing(0)
        .Padding(24, 8);

    private static MauiReactor.VStack Move(Color ink) =>
        VStack(
            Section("Move"),
            Row("Opacity", () => PageNavigation.Push<OpacityExample>(), ink),
            Row("Translate", () => PageNavigation.Push<TranslateExample>(), ink),
            Row("Anchor", () => PageNavigation.Push<AnchorExample>(), ink),
            Row("Rotate", () => PageNavigation.Push<RotateExample>(), ink),
            Row("Perspective", () => PageNavigation.Push<PerspectiveExample>(), ink))
        .Spacing(0);

    private static MauiReactor.VStack Easing(Color ink) =>
        VStack(
            Section("Easing"),
            Row("Bounce", () => PageNavigation.Push<BounceExample>(), ink),
            Row("Bezier", () => PageNavigation.Push<BezierExample>(), ink),
            Row("Rate", () => PageNavigation.Push<RateExample>(), ink))
        .Spacing(0);

    private static MauiReactor.VStack Spring(Color ink) =>
        VStack(
            Section("Spring"),
            Row("Gentle spring", () => PageNavigation.Push<SpringExample>(), ink),
            Row("Snappy spring", () => PageNavigation.Push<SpringTimelineExample>(), ink),
            Row("Settle", () => PageNavigation.Push<SettleExample>(), ink))
        .Spacing(0);

    private static MauiReactor.VStack Paint(Color ink) =>
        VStack(
            Section("Color"),
            Row("Color", () => PageNavigation.Push<ColorExample>(), ink),
            Row("Color stops", () => PageNavigation.Push<ColorStopsExample>(), ink))
        .Spacing(0);

    private static MauiReactor.VStack Measure(Color ink) =>
        VStack(
            Section("Size"),
            Row("Size", () => PageNavigation.Push<SizeExample>(), ink),
            Row("Width to content", () => PageNavigation.Push<WidthToContentExample>(), ink),
            Row("Height to content", () => PageNavigation.Push<HeightToContentExample>(), ink))
        .Spacing(0);

    private static MauiReactor.VStack Corners(Color ink) =>
        VStack(
            Section("Corner"),
            Row("Corner", () => PageNavigation.Push<CornerExample>(), ink),
            Row("Radius stops", () => PageNavigation.Push<RadiusStopsExample>(), ink))
        .Spacing(0);

    private static MauiReactor.VStack Frames(Color ink) =>
        VStack(
            Section("Keyframes"),
            Row("Track frames", () => PageNavigation.Push<TrackFramesExample>(), ink),
            Row("State frames", () => PageNavigation.Push<StateFramesExample>(), ink))
        .Spacing(0);

    private static MauiReactor.VStack Place(Color ink) =>
        VStack(
            Section("Placement"),
            Row("Together", () => PageNavigation.Push<TogetherExample>(), ink),
            Row("Target", () => PageNavigation.Push<TargetExample>(), ink),
            Row("Template", () => PageNavigation.Push<TemplateExample>(), ink),
            Row("Rows", () => PageNavigation.Push<RowsExample>(), ink))
        .Spacing(0);

    private static MauiReactor.Label Section(string title) =>
        Label(title).FontSize(13).TextColor(Muted).Margin(0, 24, 0, 0);

    private static MauiReactor.Grid Row(string title, Action open, Color ink) =>
        Grid(
            "44",
            "*,auto",
            Label(title).FontSize(16).TextColor(ink).VCenter(),
            Chevron().GridColumn(1).VCenter())
        .HFill()
        .BackgroundColor(Colors.Transparent)
        .OnTapped(open);

    private static MauiReactor.Image Chevron() =>
        Image(PhosphorIcons.CaretRight)
            .Width(20)
            .Height(20)
            .Aspect(Aspect.AspectFit)
            .InputTransparent(inputTransparent: true);
}
