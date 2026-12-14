using ReactorForge;

namespace Sample.Components;

/// <summary>
/// A component the app draws. It owns the four slides and selects one with the carousel or a dot.
/// </summary>
internal static class Indicator
{
    public static void Register() => Forge.Component("indicator", (_, _, _) => new Custom());

    private sealed class TestModel
    {
        public string Title { get; set; } = "";

        public string SubTitle { get; set; } = "";

        public string Description { get; set; } = "";
    }

    private sealed class CustomState
    {
        public List<TestModel> Models { get; set; } = [];

        public TestModel? SelectedModel { get; set; }
    }

    private sealed class Custom : Component<CustomState>
    {
        private MauiControls.CarouselView? _carouselView;

        protected override void OnMounted()
        {
            State.Models =
            [
                new TestModel
                {
                    Title = "Lorem Ipsum Dolor Sit Amet",
                    SubTitle = "Consectetur Adipiscing Elit",
                    Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed in libero non quam accumsan sodales vel vel nunc.",
                },
                new TestModel
                {
                    Title = "Praesent Euismod Tristique",
                    SubTitle = "Vestibulum Fringilla Egestas",
                    Description = "Praesent euismod tristique vestibulum. Vivamus vestibulum justo in massa aliquam, id facilisis odio feugiat. Duis euismod massa id elit imperdiet.",
                },
                new TestModel
                {
                    Title = "Aliquam Erat Volutpat",
                    SubTitle = "Aenean Feugiat In Mollis",
                    Description = "Aliquam erat volutpat. Aenean feugiat in mollis ac. Nullam eget justo ut orci dictum auctor.",
                },
                new TestModel
                {
                    Title = "Suspendisse Tincidunt",
                    SubTitle = "Faucibus Ligula Quis",
                    Description = "Suspendisse tincidunt, arcu eget auctor efficitur, nulla justo tristique neque, et fermentum orci ante eget nunc.",
                },
            ];
            State.SelectedModel = State.Models[0];
            base.OnMounted();
        }

        public override VisualNode Render()
        {
            return VStack(
                    Grid(
                        "*,40",
                        "*",
                        new MauiReactor.CarouselView(view => _carouselView = view)
                            .HeightRequest(200)
                            .HorizontalScrollBarVisibility(ScrollBarVisibility.Never)
                            .ItemsSource(State.Models, Slide)
                            .CurrentItem(() => State.SelectedModel!)
                            .OnCurrentItemChanged((sender, args) => SetState(state => state.SelectedModel = (TestModel)args.CurrentItem)),
                        HStack([.. State.Models.Select(Dot)])
                            .Spacing(5)
                            .HCenter()
                            .VCenter()
                            .GridRow(1)))
                .Padding(8, 0)
                .VCenter();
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

        private MauiReactor.Image Dot(TestModel item)
        {
            return new MauiReactor.Image(ReferenceEquals(State.SelectedModel, item) ? "sun.png" : "circle.png")
                .WidthRequest(20)
                .HeightRequest(20)
                .OnTapped(() => SetState(state => state.SelectedModel = item, false));
        }
    }
}
