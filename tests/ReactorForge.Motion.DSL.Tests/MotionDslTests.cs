using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.Motion.DSL.Tests;

public sealed class MotionDslTests
{
    [Fact]
    public void Define_round_trips_a_reactor_motion_recipe()
    {
        var node = ForgeDsl.VStack(ForgeDsl.Label(ForgeDsl.Path("title")).Id("title"))
            .Motion(ForgeMotionDsl.Define(motion => motion.FadeIn().WithDuration(280).WithDelay(80)).Target("title"));

        var json = ForgeMotionDsl.Write(node);
        var motion = Assert.Single(ForgeMotionDsl.Read(json).Motions());

        Assert.Equal("title", motion.Target);
        Assert.True(motion.Steps[0] is FadeIn);
        Assert.True(motion.Steps[1] is WithDuration { Milliseconds: 280 });
        Assert.True(motion.Steps[2] is WithDelay { Milliseconds: 80 });
        Assert.Contains("\"fadeIn\"", json, StringComparison.Ordinal);
        Assert.Contains("\"withDuration\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Slide_stagger_and_then_round_trip()
    {
        var pulse = ForgeMotionDsl.Define(motion => motion.Scale(1, 1.12).WithDuration(200));
        var node = ForgeDsl.Label(ForgeDsl.Path("title")).Motion(ForgeMotionDsl.Define(motion => motion
            .SlideIn(SlideFrom.Left)
            .Stagger(40, StaggerFrom.Center, columns: 3, rows: 4)
            .Then(pulse, id: "pulse", target: "title", offset: 80)));

        var motion = Assert.Single(ForgeMotionDsl.Read(ForgeMotionDsl.Write(node)).Motions());
        Assert.True(motion.Steps[0] is SlideIn { From: SlideFrom.Left, Distance: 24 });
        Assert.True(motion.Steps[1] is Stagger
        {
            StepMilliseconds: 40,
            From: StaggerFrom.Center,
            Columns: 3,
            Rows: 4,
        });
        Assert.True(motion.Steps[2] is Then
        {
            Id: "pulse",
            Target: "title",
            Offset: 80,
            Next.Steps: [_, WithDuration { Milliseconds: 200 }, ..],
        });
    }

    [Fact]
    public void A_document_round_trips_motions_on_a_page_and_a_template()
    {
        var card = ForgeDsl.Label(ForgeDsl.Path("title")).Motion(ForgeMotionDsl.Define(motion => motion.FadeIn()));
        var page = ForgeDsl.Use("card").Motion(ForgeMotionDsl.Define(motion => motion.FadeIn()).Target("title"));
        var document = ForgeDsl.Document().Define("card", card).Page("show", page);
        var json = ForgeMotionDsl.Write(document);

        var restored = ForgeMotionDsl.ReadDocument(json);

        Assert.True(Assert.Single(restored.Components["card"].Motions()).Steps[0] is FadeIn);
        Assert.Equal("title", Assert.Single(restored.Pages["show"].Motions()).Target);
        Assert.Equal(VersionOf(json), restored.Version, StringComparer.Ordinal);
        Assert.NotEqual(document.Version, restored.Version, StringComparer.Ordinal);
    }

    [Fact]
    public void Version_matches_the_dsl_when_the_document_has_no_motions()
    {
        var document = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")));
        var json = ForgeMotionDsl.Write(document);

        Assert.Equal(document.Version, VersionOf(json), StringComparer.Ordinal);
    }

    [Fact]
    public void Version_changes_when_a_motion_changes()
    {
        var plain = ForgeDsl.Document().Page("home", ForgeDsl.Label(ForgeDsl.Path("title")));
        var faded = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Label(ForgeDsl.Path("title")).Motion(ForgeMotionDsl.Define(motion => motion.FadeIn())));
        var moved = ForgeDsl.Document().Page(
            "home",
            ForgeDsl.Label(ForgeDsl.Path("title")).Motion(ForgeMotionDsl.Define(motion => motion.FadeOut())));

        var fadedVersion = VersionOf(ForgeMotionDsl.Write(faded));

        Assert.NotEqual(VersionOf(ForgeMotionDsl.Write(plain)), fadedVersion, StringComparer.Ordinal);
        Assert.NotEqual(fadedVersion, VersionOf(ForgeMotionDsl.Write(moved)), StringComparer.Ordinal);
    }

    [Fact]
    public void The_core_serializer_leaves_the_motions_array_out()
    {
        var node = ForgeDsl.Label(ForgeDsl.Path("title")).Motion(ForgeMotionDsl.Define(motion => motion.FadeIn()).Target("title"));

        var core = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);

        Assert.DoesNotContain("\"motions\"", core, StringComparison.Ordinal);
        Assert.Contains("\"motions\"", ForgeMotionDsl.Write(node), StringComparison.Ordinal);
    }

    [Fact]
    public void Motion_appends_and_an_empty_call_changes_nothing()
    {
        var node = ForgeDsl.Label(ForgeDsl.Path("title"))
            .Motion()
            .Motion(ForgeMotionDsl.Define(motion => motion.FadeIn()))
            .Motion(ForgeMotionDsl.Define(motion => motion.SlideIn(SlideFrom.Bottom)));

        Assert.Equal(2, node.Motions().Count);
        Assert.True(node.Motions()[0].Steps[0] is FadeIn);
        Assert.True(node.Motions()[1].Steps[0] is SlideIn);
    }

    [Fact]
    public void A_titled_page_keeps_a_motion_added_on_the_stored_node()
    {
        var body = ForgeDsl.Label(ForgeDsl.Path("title")) with
        {
            Title = "Home",
        };
        body = body.Motion(ForgeMotionDsl.Define(motion => motion.FadeIn()));
        var document = ForgeDsl.Document().Page("show", body);

        var restored = ForgeMotionDsl.ReadDocument(ForgeMotionDsl.Write(document));

        Assert.Equal("Home", restored.Pages["show"].Title);
        Assert.True(Assert.Single(restored.Pages["show"].Motions()).Steps[0] is FadeIn);
    }

    [Fact]
    public void Read_rejects_an_unknown_call()
    {
        var error = Assert.Throws<JsonException>(() => ForgeMotionDsl.Read("""
            { "name": "label", "motions": [ { "steps": [ { "trigger": "appear" } ] } ] }
            """));

        Assert.Contains("trigger", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Define_rejects_a_null_recipe() =>
        Assert.Throws<ArgumentNullException>(() => ForgeMotionDsl.Define(null!));

    [Fact]
    public void WithEasing_rejects_an_unknown_curve()
    {
        var error = Assert.Throws<ArgumentException>(() =>
            ForgeMotionDsl.Define(motion => motion.WithEasing("snap")));

        Assert.Contains("snap", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Stagger_rejects_a_partial_grid() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ForgeMotionDsl.Define(motion => motion.Stagger(40, columns: 3)));

    [Fact]
    public void Motion_rejects_a_null_instruction()
    {
        var node = ForgeDsl.Label(ForgeDsl.Path("title"));

        Assert.Throws<ArgumentNullException>(() => node.Motion(null!));
    }

    [Fact]
    public void Timeline_round_trips_the_empty_form()
    {
        var intro = ForgeMotionDsl.Define(motion => motion.FadeIn().SlideIn(SlideFrom.Left, 48));
        var pulse = ForgeMotionDsl.Define(motion => motion.Scale(1, 1.12).WithDuration(200));
        var motion = ForgeMotionDsl.Timeline(duration: 280, easing: "cubicOut", delay: 300)
            .Add(intro, id: "intro")
            .Then(pulse, "pulse");

        var restored = Assert.Single(ForgeMotionDsl.Read(ForgeMotionDsl.Write(ForgeDsl.Label(ForgeDsl.Path("title")).Motion(motion))).Motions());

        Assert.True(restored.Timeline is { Duration: 280, Easing: "cubicOut", Delay: 300, Beat: null });
        Assert.True(restored.Steps[0] is Add { Id: "intro" });
        Assert.True(restored.Steps[1] is Then { Id: "pulse" });
    }

    [Fact]
    public void Timeline_round_trips_the_first_beat()
    {
        var motion = ForgeMotionDsl.Timeline(beat => beat.FadeIn().SlideIn(SlideFrom.Left, 48), "intro")
            .Then(ForgeMotionDsl.Define(next => next.Scale(1, 1.12).WithDuration(200)), "pulse")
            .WithDuration(280)
            .WithEasing("cubicOut");

        var restored = Assert.Single(ForgeMotionDsl.Read(ForgeMotionDsl.Write(ForgeDsl.Label(ForgeDsl.Path("title")).Motion(motion))).Motions());

        Assert.Equal("intro", restored.Timeline?.Id);
        Assert.True(restored.Timeline?.Beat?.Steps[0] is FadeIn);
        Assert.True(restored.Steps[0] is Then { Id: "pulse" });
        Assert.True(restored.Steps[1] is WithDuration { Milliseconds: 280 });
        Assert.True(restored.Steps[2] is WithEasing { Name: "cubicOut" });
    }

    [Fact]
    public void Timeline_round_trips_its_defaults()
    {
        var motion = ForgeMotionDsl.Timeline(
            duration: 320,
            easing: new CubicBezier(0.2, 0.8, 0.2, 1),
            yoyo: true,
            stagger: new Stagger(90),
            colorSpace: ColorSpace.Rgb,
            perspective: 0.001,
            pose: true);
        var sprung = ForgeMotionDsl.Timeline(spring: Spring.Gentle, springVelocity: 2);

        var restored = ForgeMotionDsl.Read(ForgeMotionDsl.Write(ForgeDsl.Label(ForgeDsl.Path("title")).Motion(motion, sprung))).Motions();

        Assert.True(restored[0].Timeline is
        {
            Duration: 320,
            Curve: CubicBezier { X1: 0.2, Y1: 0.8, X2: 0.2, Y2: 1 },
            Yoyo: true,
            Stagger: Stagger { StepMilliseconds: 90, From: StaggerFrom.Start },
            ColorSpace: ColorSpace.Rgb,
            Perspective: 0.001,
            Pose: true,
        });
        Assert.True(restored[1].Timeline is { Spring: Spring { Stiffness: 90, Damping: 18, Mass: 1 }, SpringVelocity: 2 });
    }

    [Fact]
    public void A_recipe_round_trips_springs_color_path_size_and_keyframes()
    {
        var motion = ForgeMotionDsl.Define(recipe => recipe
            .Opacity(0, 1)
            .Settle(Spring.Snappy)
            .TranslateX(0, 40)
            .WithDuration(280)
            .BackgroundColor("Red", "Lime")
            .WithColorSpace(ColorSpace.Rgb)
            .Path("M20,50 C20,-50 180,150 180,50", orient: true)
            .Width(40, 120)
            .HeightToContent(12)
            .CornerRadius(8)
            .WithPose()
            .FromPlace()
            .Opacity(frames => frames.At(0, 0).At(1, 1))
            .Scale(frames => frames.At(0, 0.8).At(0.6, 1.08, "cubicOut").At(1, 1))
            .Keyframes((0, state => state.Scale(1)), (1, state => state.Opacity(1).Scale(1)))
            .WithSpring(new Spring(220, 18, 1), velocity: 4));

        var restored = Assert.Single(ForgeMotionDsl.Read(ForgeMotionDsl.Write(ForgeDsl.Label(ForgeDsl.Path("title")).Motion(motion))).Motions());

        Assert.True(restored.Steps[1] is Settle { Spring.Stiffness: 400, Velocity: 0 });
        Assert.True(restored.Steps[4] is BackgroundColor { From: "Red", To: "Lime" });
        Assert.True(restored.Steps[5] is WithColorSpace { Space: ColorSpace.Rgb });
        Assert.True(restored.Steps[6] is Path { Data: "M20,50 C20,-50 180,150 180,50", From: 0, To: 1, Orient: true });
        Assert.True(restored.Steps[7] is Width { From: 40, To: 120 });
        Assert.True(restored.Steps[8] is HeightToContent { From: 12 });
        Assert.True(restored.Steps[9] is CornerRadius { From: null, To.TopLeft: 8 });
        Assert.True(restored.Steps[10] is WithPose);
        Assert.True(restored.Steps[11] is FromPlace);
        Assert.True(restored.Steps[12] is Frames { Call: "opacity", Stops: [KeyframeStop<double> { At: 0, Value: 0 }, { At: 1, Value: 1 }] });
        Assert.True(restored.Steps[13] is Frames { Call: "scale" });
        Assert.True(restored.Steps[14] is Keyframes { Frames: [Keyframe { At: 0 }, { At: 1 }] });
        Assert.True(restored.Steps[15] is WithSpring { Spring.Stiffness: 220, Spring.Damping: 18, Spring.Mass: 1, Velocity: 4 });
    }

    [Fact]
    public void Add_round_trips_a_bind_index()
    {
        var motion = ForgeMotionDsl.Timeline(easing: "cubicOut")
            .Add(ForgeMotionDsl.Define(child => child.TranslateX(0, 48).WithDuration(300)), target: 0)
            .Add(ForgeMotionDsl.Define(child => child.Rotate(0, 80).WithDuration(300)), at: 100, target: 1);

        var restored = Assert.Single(ForgeMotionDsl.Read(ForgeMotionDsl.Write(ForgeDsl.Label(ForgeDsl.Path("title")).Motion(motion))).Motions());

        Assert.True(restored.Steps[0] is Add { Index: 0, Target: null });
        Assert.True(restored.Steps[1] is Add { At: 100, Index: 1, Target: null });
    }

    [Fact]
    public void An_id_survives_later_steps_and_a_target()
    {
        var motion = ForgeMotionDsl.Define(motion => motion.Id("intro").FadeIn().WithDuration(280)).Target("title");

        var restored = Assert.Single(ForgeMotionDsl.Read(ForgeMotionDsl.Write(ForgeDsl.Label(ForgeDsl.Path("title")).Motion(motion))).Motions());

        Assert.Equal("intro", restored.Id);
        Assert.Equal("title", restored.Target);
        Assert.True(restored.Steps[0] is FadeIn);
        Assert.True(restored.Steps[1] is WithDuration { Milliseconds: 280 });
    }

    [Fact]
    public void A_button_action_passes_the_named_player()
    {
        var intro = ForgeMotionDsl.Player("intro", ForgeMotionDsl.Define(motion => motion.FadeIn()));
        var button = ForgeDsl.Button(ForgeDsl.Lit("Play")).On("tap", ForgeMotionDsl.Forward(intro));

        var restored = ForgeMotionDsl.Read(ForgeMotionDsl.Write(button));

        Assert.Equal("intro", intro.Id);
        Assert.Equal(new PlayerCall("forward", "intro"), restored.Player());
    }

    [Fact]
    public void Forward_rejects_a_player_with_no_name()
    {
        var motion = ForgeMotionDsl.Define(motion => motion.FadeIn());

        Assert.Throws<ArgumentException>(() => ForgeMotionDsl.Forward(motion));
    }

    [Fact]
    public void A_player_call_listens_for_tap()
    {
        var intro = ForgeMotionDsl.Player("intro", ForgeMotionDsl.Define(motion => motion.FadeIn()));

        Assert.Throws<ArgumentException>(() => ForgeDsl.Button(ForgeDsl.Lit("Play")).On("submit", ForgeMotionDsl.Forward(intro)));
    }

    [Fact]
    public void A_player_call_round_trips_on_the_button()
    {
        var node = ForgeDsl.VStack(
            ForgeDsl.Button(ForgeDsl.Path("Play")).Forward("intro"),
            ForgeDsl.Button(ForgeDsl.Path("Back")).Reverse("intro"),
            ForgeDsl.Button(ForgeDsl.Path("Hold")).Pause("intro"),
            ForgeDsl.Button(ForgeDsl.Path("Start")).Reset("intro"),
            ForgeDsl.Button(ForgeDsl.Path("Go")).Resume("intro"));

        var restored = ForgeMotionDsl.Read(ForgeMotionDsl.Write(node));

        Assert.Equal(new PlayerCall("forward", "intro"), restored.Children[0].Player());
        Assert.Equal(new PlayerCall("reverse", "intro"), restored.Children[1].Player());
        Assert.Equal(new PlayerCall("pause", "intro"), restored.Children[2].Player());
        Assert.Equal(new PlayerCall("reset", "intro"), restored.Children[3].Player());
        Assert.Equal(new PlayerCall("resume", "intro"), restored.Children[4].Player());
    }

    [Fact]
    public void The_core_serializer_leaves_the_player_call_out()
    {
        var node = ForgeDsl.Button(ForgeDsl.Path("Play")).Forward("intro");

        var core = JsonSerializer.Serialize(node, JsonSerializerOptions.Web);

        Assert.DoesNotContain("\"player\"", core, StringComparison.Ordinal);
        Assert.Contains("\"player\"", ForgeMotionDsl.Write(node), StringComparison.Ordinal);
        Assert.Contains("\"forward\"", ForgeMotionDsl.Write(node), StringComparison.Ordinal);
    }

    [Fact]
    public void A_later_with_drops_the_player_call()
    {
        var button = ForgeDsl.Button(ForgeDsl.Path("Play")).Forward("intro") with
        {
            Id = "go",
        };

        Assert.Null(button.Player());
        Assert.Equal("go", button.Id);
    }

    [Fact]
    public void Forward_rejects_an_empty_id() =>
        Assert.Throws<ArgumentException>(() => ForgeDsl.Button(ForgeDsl.Path("Play")).Forward(""));

    [Fact]
    public void Read_rejects_an_unknown_player_call()
    {
        var error = Assert.Throws<JsonException>(() => ForgeMotionDsl.Read("""
            { "name": "button", "player": { "trigger": "intro" } }
            """));

        Assert.Contains("trigger", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Read_rejects_two_player_calls()
    {
        var error = Assert.Throws<JsonException>(() => ForgeMotionDsl.Read("""
            { "name": "button", "player": { "forward": "intro", "reset": "intro" } }
            """));

        Assert.Contains("player", error.Message, StringComparison.Ordinal);
    }

    private static string VersionOf(string json)
    {
        var root = JsonNode.Parse(json) as JsonObject
            ?? throw new JsonException("A Reactor.Forge document must be a JSON object.");
        var written = root["version"]?.GetValue<string>()
            ?? throw new JsonException("version must be a string.");
        root.Remove("version");
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(root.ToJsonString(JsonSerializerOptions.Web))));
        Assert.Equal(hash, written, StringComparer.Ordinal);
        return written;
    }
}
