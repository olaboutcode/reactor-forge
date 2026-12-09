using ReactorForge.DSL;
using ReactorForge.Motion.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the motion document.
/// Each recipe plays forward when its view appears.
/// Play runs that recipe from the start. Reset returns it to the start pose.
/// A light grey line separates the recipes.
/// <c>Motion</c> is the last call on a node. A later <c>with</c> drops it.
/// The response is <c>ForgeMotionDsl.Write</c>. The core serializer leaves <c>motions</c> out.
/// </summary>
public static class GetMotionEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Paper = "#F7F5F2";

    private const string Primary = "#512BD4";

    private const string Magenta = "#D600AA";

    private const string White = "#FFFFFF";

    private const string Line = "#E5E5EA";

    private const uint Duration = 900;

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/motion", Handle).WithName("GetMotion");
    }

    private static IResult Handle() => Results.Text(ForgeMotionDsl.Write(MotionDocument()), "application/json");

    private static ForgeDocument MotionDocument()
    {
        return ForgeDsl
            .Document("motion")
            .Define("chip", Chip())
            .Page(
                "show",
                Page(),
                "Motion");
    }

    private static ComponentNode Page()
    {
        return ForgeDsl
            .ScrollView(Body())
            .VFill();
    }

    private static ComponentNode Body() => Stack(Entrance(), Timing(), Surface(), Placement());

    private static ComponentNode Entrance()
    {
        return Group(
            Heading("Fade"),
            Note("FadeIn runs opacity from 0 to 1 over 900 milliseconds, on cubicOut."),
            Play(Mark("Fade in"), ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(Duration).WithEasing("cubicOut"))),
            Note("FadeOut waits 600 milliseconds, then runs opacity to 0."),
            Play(Mark("Fade out"), ForgeMotionDsl.Define(motion => motion.FadeOut().WithDelay(600).WithDuration(Duration))),
            Heading("Slide"),
            Note("SlideIn starts 96 points off the left edge. SlideOut leaves toward the right after the same delay."),
            Play(Mark("Slide in"), ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 96).WithDuration(Duration).WithEasing("cubicOut"))),
            Play(Mark("Slide out"), ForgeMotionDsl.Define(motion => motion.SlideOut(SlideFrom.Right, 96).WithDelay(600).WithDuration(Duration))),
            Heading("Scale"),
            Note("ScaleIn starts at 0.6. ScaleOut ends at 0.6 after the delay."),
            Play(Mark("Scale in"), ForgeMotionDsl.Define(motion => motion.ScaleIn(0.6).WithDuration(Duration))),
            Play(Mark("Scale out"), ForgeMotionDsl.Define(motion => motion.ScaleOut(0.6).WithDelay(600).WithDuration(Duration))),
            Heading("Opacity and translate"),
            Note("Opacity runs from 1 to 0.25. Translate moves 48 points right and 24 points down."),
            Play(Mark("Opacity"), ForgeMotionDsl.Define(motion => motion.Opacity(1, 0.25).WithDuration(Duration))),
            Play(Square(Primary), ForgeMotionDsl.Define(motion => motion.Translate(0, 0, 48, 24).WithDuration(Duration))),
            Heading("Anchor and rotate"),
            Note("AnchorX 0 and AnchorY 1 keep the bottom-left corner still while Scale runs from 1 to 1.6. The next square rotates from 0 to 180 degrees."),
            Play(Square(Primary), ForgeMotionDsl.Define(motion => motion.AnchorX(0).AnchorY(1).Scale(1, 1.6).WithDuration(Duration))),
            Play(Square(Magenta), ForgeMotionDsl.Define(motion => motion.Rotate(0, 180).WithDuration(Duration))),
            Note("Perspective is 0.004. RotateY runs from 0 to 70 degrees."),
            Play(Card(), ForgeMotionDsl.Define(motion => motion.Perspective(0.004).RotateY(0, 70).WithDuration(Duration))));
    }

    private static ComponentNode Timing()
    {
        return Group(
            Heading("Easing and rate"),
            Note("The first slide uses bounceOut. The second uses a cubic bezier. Both travel 80 points from the left."),
            Play(Mark("Bounce"), ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 80).WithEasing("bounceOut").WithDuration(Duration))),
            Play(Mark("Bezier"), ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 80).WithEasing(0.2, 0.8, 0.2, 1).WithDuration(Duration))),
            Note("Both squares travel 140 points. The second sets withRate to 2, so that travel takes half the time."),
            Play(Square(Primary, 36), ForgeMotionDsl.Define(motion => motion.TranslateX(0, 140).WithDuration(1200))),
            Play(Square(Magenta, 36), ForgeMotionDsl.Define(motion => motion.TranslateX(0, 140).WithDuration(1200).WithRate(2))),
            Heading("Repeat"),
            Note("TranslateX runs 64 points, then reverses. Repeat is 4, so the square travels forward and back four times."),
            Play(Square(Primary, 36), ForgeMotionDsl.Define(motion => motion.TranslateX(0, 64).WithDuration(500).Repeat(4).Yoyo())),
            Heading("Timeline"),
            Note("The empty timeline sets the beat default to 700 milliseconds and cubicOut, and waits 200 milliseconds. Add places the fade and the slide. Then places the scale after that beat."),
            Timeline(),
            Note("This timeline's first beat is the fade and the slide. Then adds the rotation. withDuration and withEasing apply to the beats that did not set their own."),
            FirstBeat(),
            Heading("Spring"),
            Note("WithSpring uses the gentle spring. The square moves 120 points on X. Duration is not set."),
            Play(Square(Primary), ForgeMotionDsl.Define(motion => motion.TranslateX(0, 120).WithSpring(Spring.Gentle))),
            Note("This timeline's spring is snappy, and springVelocity is 2. The beat is a translate of 120 points."),
            Play(Square(Magenta), ForgeMotionDsl.Timeline(spring: Spring.Snappy, springVelocity: 2).Add(ForgeMotionDsl.Define(motion => motion.TranslateX(0, 120)))),
            Note("Settle springs the translate that is already on the recipe. The spring is snappy."),
            Play(Square(Primary, 36), ForgeMotionDsl.Define(motion => motion.TranslateX(0, 80).Settle(Spring.Snappy))));
    }

    private static ComponentNode Surface()
    {
        return Group(
            Heading("Color"),
            Note("BackgroundColor runs from the purple to the magenta in RGB. The fill is the background, and the box color is transparent."),
            Play(Paint(Primary), ForgeMotionDsl.Define(motion => motion.BackgroundColor(Primary, Magenta).WithColorSpace(ColorSpace.Rgb).WithDuration(Duration))),
            Note("The color stops are purple, magenta, then the darker purple."),
            ColorStops(),
            Heading("Size"),
            Note("Width runs from 48 to 180. Height runs from 48 to 96."),
            Play(Square(Primary), ForgeMotionDsl.Define(motion => motion.Width(48, 180).Height(48, 96).WithDuration(Duration))),
            Note("WidthToContent starts at 20 and measures the label. HeightToContent starts at 20. The wrapped label has a width of 140."),
            Play(Caption("Width follows the text").HeightRequest(36), ForgeMotionDsl.Define(motion => motion.WidthToContent(20).WithDuration(Duration))),
            Play(Caption("This sentence wraps, and the height follows the wrapped lines.").WidthRequest(140), ForgeMotionDsl.Define(motion => motion.HeightToContent(20).WithDuration(Duration))),
            Heading("Corner"),
            Note("CornerRadius runs from 0 to 36 on the box."),
            Play(Square(Primary, 88).CornerRadius(0), ForgeMotionDsl.Define(motion => motion.CornerRadius(0, 36).WithDuration(Duration))),
            Note("The radius stops are square, then 8, then a wide top-left and bottom-left."),
            RadiusStops(),
            Heading("Path"),
            Note("The dot rises along the curve and returns to the same height on the right. orient is true."),
            Example(Stage(Shown(Dot(), ForgeMotionDsl.Define(motion => motion.Path("M24,120 C24,24 220,24 220,120", orient: true).WithDuration(1400).WithEasing("cubicInOut"))))),
            Heading("Keyframes"),
            Note("Opacity stops at 0, 1, and 1. Scale stops at 0.8, 1.08 on cubicOut, and 1."),
            TrackFrames(),
            Note("Each whole-state keyframe sets the properties named in that step. Omitted properties hold the last value."),
            StateFrames());
    }

    private static ComponentNode Placement()
    {
        return Group(
            Heading("Together"),
            Note("And plays the fade and the slide from the bottom in one recipe."),
            Play(Mark("And"), ForgeMotionDsl.Define(motion => motion.FadeIn().And(ForgeMotionDsl.Define(slide => slide.SlideIn(SlideFrom.Bottom, 36))).WithDuration(Duration))),
            Heading("Target"),
            Note("The recipe is on the stack. target is the child id title, so the child fades and slides."),
            Targeted(),
            Heading("Template"),
            Note("The chip template carries FadeIn. Use places that template."),
            Example(ForgeDsl.Use("chip")),
            Heading("Rows"),
            Note("One fades in. Two slides in from the left. Three scales up from 0.4. Each row binds its own recipe."),
            Rows());
    }

    private static ComponentNode Targeted()
    {
        return Example(ForgeDsl
            .VStack(Mark("Targeted child").Id("title"))
            .Motion(ForgeMotionDsl.Define(motion => motion.FadeIn().SlideIn(SlideFrom.Left, 48).WithDuration(Duration)).Target("title")));
    }

    private static ComponentNode Chip() =>
        Shown(Mark("Template"), ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(Duration)));

    private static ComponentNode Card() =>
        ForgeDsl.BoxView().Color(Primary).WidthRequest(120).HeightRequest(72).CornerRadius(8).HStart();

    private static ComponentNode Timeline() =>
        Play(
            Mark("Timeline"),
            ForgeMotionDsl.Timeline(duration: 700, easing: "cubicOut", delay: 200)
                .Add(ForgeMotionDsl.Define(motion => motion.FadeIn().SlideIn(SlideFrom.Left, 48)), id: "intro")
                .Then(ForgeMotionDsl.Define(motion => motion.Scale(1, 1.12).WithDuration(240)), "pulse"));

    private static ComponentNode FirstBeat() =>
        Play(
            Mark("First beat"),
            ForgeMotionDsl.Timeline(beat => beat.FadeIn().SlideIn(SlideFrom.Right, 48), "intro")
                .Then(ForgeMotionDsl.Define(motion => motion.Rotate(0, 12).WithDuration(240)), "turn")
                .WithDuration(700)
                .WithEasing("cubicOut"));

    private static ComponentNode ColorStops() =>
        Play(
            Paint(Primary),
            ForgeMotionDsl.Define(motion => motion
                .BackgroundColor(frames => frames.At(0, Primary).At(0.5, Magenta).At(1, "#2B0B98"))
                .WithColorSpace(ColorSpace.Rgb)
                .WithDuration(Duration)));

    private static ComponentNode RadiusStops() =>
        Play(
            Square(Magenta, 88).CornerRadius(0),
            ForgeMotionDsl.Define(motion => motion
                .CornerRadius(frames => frames.At(0, Radius.Uniform(0)).At(0.5, Radius.Uniform(8)).At(1, new Radius(28, 4, 28, 4)))
                .WithDuration(Duration)));

    private static ComponentNode TrackFrames() =>
        Play(
            Mark("Track frames"),
            ForgeMotionDsl.Define(motion => motion
                .Opacity(frames => frames.At(0, 0).At(0.35, 1).At(1, 1))
                .Scale(frames => frames.At(0, 0.8).At(0.6, 1.08, "cubicOut").At(1, 1))
                .WithDuration(Duration)));

    private static ComponentNode StateFrames() =>
        Play(
            Mark("State frames"),
            ForgeMotionDsl.Define(motion => motion
                .Keyframes(
                    (0, state => state.Scale(0.8).Opacity(0.2)),
                    (0.45, state => state.Scale(1.15)),
                    (1, state => state.Scale(1).Opacity(1)))
                .WithDuration(Duration)));

    private static ComponentNode Group(params ComponentNode[] children) =>
        ForgeDsl.VStack(children).Spacing(16);

    private static ComponentNode Rows()
    {
        return ForgeDsl
            .VStack(
                MotionRow("One", ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(Duration))),
                MotionRow("Two", ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Left, 96).WithDuration(Duration))),
                MotionRow("Three", ForgeMotionDsl.Define(motion => motion.ScaleIn(0.4).WithDuration(Duration))))
            .Items("rows")
            .Spacing(8);
    }

    private static ComponentNode MotionRow(string title, Motion motion) =>
        Play(
            ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22).TextColor(Ink),
            motion)
        .When(ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit(title)));

    private static ComponentNode Play(ComponentNode node, Motion motion) => Example(Shown(node, motion));

    private static ComponentNode Shown(ComponentNode node, Motion motion) => node.Motion(motion);

    private static ComponentNode Example(ComponentNode content)
    {
        return ForgeDsl
            .VStack(
                content,
                Controls(),
                Rule())
            .Spacing(12);
    }

    private static ComponentNode Controls()
    {
        return ForgeDsl
            .HStack(
                Cue("Play"),
                Cue("Reset"))
            .Spacing(12)
            .HStart();
    }

    private static ComponentNode Cue(string title)
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit(title))
            .FontSize(14)
            .TextColor(Primary)
            .BackgroundColor(Paper)
            .CornerRadius(8)
            .Padding(16, 8)
            .HeightRequest(36);
    }

    private static ComponentNode Rule()
    {
        return ForgeDsl
            .BoxView()
            .Color(Line)
            .HeightRequest(1)
            .HFill();
    }

    private static ComponentNode Mark(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(22)
            .TextColor(Ink);
    }

    private static ComponentNode Caption(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(White)
            .BackgroundColor(Primary)
            .Padding(8)
            .HStart();
    }

    private static ComponentNode Square(string color, double size = 72)
    {
        return ForgeDsl
            .BoxView()
            .Color(color)
            .WidthRequest(size)
            .HeightRequest(size)
            .CornerRadius(8)
            .HStart();
    }

    private static ComponentNode Paint(string color)
    {
        return ForgeDsl
            .BoxView()
            .Color("Transparent")
            .BackgroundColor(color)
            .WidthRequest(88)
            .HeightRequest(88)
            .CornerRadius(8)
            .HStart();
    }

    private static ComponentNode Dot()
    {
        return ForgeDsl
            .BoxView()
            .Color(Magenta)
            .WidthRequest(20)
            .HeightRequest(20)
            .CornerRadius(10)
            .HStart()
            .VStart();
    }

    private static ComponentNode Stage(ComponentNode child)
    {
        return ForgeDsl
            .Border(child)
            .BackgroundColor(Paper)
            .Padding(16)
            .StrokeThickness(0)
            .HeightRequest(220)
            .HFill();
    }

    private static ComponentNode Stack(params ComponentNode[] children)
    {
        return ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .VStart();
    }

    private static ComponentNode Heading(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Ink);
    }

    private static ComponentNode Note(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Muted);
    }
}
