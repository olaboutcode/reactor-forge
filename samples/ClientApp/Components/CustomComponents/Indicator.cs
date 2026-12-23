using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.CustomComponents;

/// <summary>
/// A component the app draws. The value is the slides. A carousel or a dot selects one.
/// </summary>
internal static class Indicator
{
    public static void Register(ForgeBuilder forge) =>
        forge.RegisterComponent("indicator", (value, _) => new CustomIndicator().Models(Slides(value)));

    private static List<TestModel> Slides(JsonNode? value)
    {
        if (value is not JsonArray rows)
        {
            throw new FormatException("The indicator value must be an array.");
        }

        var slides = new List<TestModel>(rows.Count);
        foreach (var row in rows)
        {
            slides.Add(Model(row));
        }

        return slides;
    }

    private static TestModel Model(JsonNode? row)
    {
        return row is JsonObject slide
            ? new TestModel
            {
                Title = Text(slide, "title"),
                SubTitle = Text(slide, "subTitle"),
                Description = Text(slide, "description"),
            }
            : throw new FormatException("An indicator slide must be an object.");
    }

    private static string Text(JsonObject slide, string name)
    {
        return slide[name] is JsonValue value && value.TryGetValue<string>(out var text) && text is not null
            ? text
            : throw new FormatException($"An indicator slide {name} must be text.");
    }

    private sealed class TestModel
    {
        public string Title { get; set; } = "";

        public string SubTitle { get; set; } = "";

        public string Description { get; set; } = "";
    }

    private sealed class CustomIndicatorState
    {
        public List<TestModel> Models { get; set; } = [];

        public int Selected { get; set; }
    }

    private sealed class CustomIndicator : Component<CustomIndicatorState>
    {
        private IReadOnlyList<TestModel> _models = [];

        private MauiControls.CarouselView? _carouselView;

        public CustomIndicator Models(IReadOnlyList<TestModel> models)
        {
            _models = models;
            return this;
        }

        protected override void OnMountedOrPropsChanged()
        {
            var index = State.Selected;
            State.Models = [.. _models];
            State.Selected = State.Models.Count == 0 ? 0 : Math.Clamp(index, 0, State.Models.Count - 1);
            base.OnMountedOrPropsChanged();
        }

        public override VisualNode Render()
        {
            var carousel = new MauiReactor.CarouselView(view => _carouselView = view)
                .HeightRequest(200)
                .HorizontalScrollBarVisibility(ScrollBarVisibility.Never)
                .ItemsSource(State.Models, Slide);
            if (State.Models.Count > 0)
            {
                carousel = carousel
                    .CurrentItem(() => State.Models[State.Selected])
                    .OnCurrentItemChanged((_, args) => Select(args.CurrentItem));
            }

            return VStack(
                    Grid(
                        "*,40",
                        "*",
                        carousel,
                        HStack([.. State.Models.Select((_, index) => Dot(index))])
                            .Spacing(5)
                            .HCenter()
                            .VCenter()
                            .GridRow(1)))
                .Padding(8, 0)
                .VCenter();
        }

        private void Select(object? current)
        {
            if (current is not TestModel model)
            {
                return;
            }

            var index = State.Models.IndexOf(model);
            if (index < 0 || index == State.Selected)
            {
                return;
            }

            SetState(state => state.Selected = index);
        }

        private static MauiReactor.Grid Slide(TestModel model)
        {
            return Grid(
                "*",
                "*",
                VStack(
                    Label(model.Title)
                        .Margin(0, 5),
                    Label(model.SubTitle)
                        .Margin(0, 5),
                    Label(model.Description)
                        .Margin(0, 8)));
        }

        private MauiReactor.Image Dot(int index)
        {
            return new MauiReactor.Image(index == State.Selected ? "sun.png" : "circle.png")
                .WidthRequest(20)
                .HeightRequest(20)
                .OnTapped(() => SetState(state => state.Selected = index, false));
        }
    }
}
