using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>Returns one document for a catalog primitive.</summary>
public static class GetForgeEndpoint
{
    private static readonly HashSet<string> Names = new(
    [
        "page",
        "vStack",
        "hStack",
        "grid",
        "scrollView",
        "vScrollView",
        "hScrollView",
        "border",
        "contentView",
        "absoluteLayout",
        "flexLayout",
        "refreshView",
        "collectionView",
        "carouselView",
        "label",
        "button",
        "image",
        "imageButton",
        "entry",
        "editor",
        "searchBar",
        "checkBox",
        "switch",
        "slider",
        "stepper",
        "datePicker",
        "timePicker",
        "picker",
        "radioButton",
        "progressBar",
        "boxView",
        "activityIndicator",
        "graphicsView",
        "indicatorView",
        "webView",
        "hybridWebView",
    ],
        StringComparer.Ordinal);

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/components/{name}", Handle).WithName("GetComponent");
    }

    private static IResult Handle(string? name)
    {
        return string.IsNullOrEmpty(name) || !Names.Contains(name)
            ? Results.NotFound()
            : Results.Ok(GetForgeResponse.From(Show(name, Node(name))));
    }

    private static ForgeDocument Show(string name, ComponentNode root) =>
        ForgeDsl.Document("component-" + name).Screen("show", root);

    const string Ink = "#1C1C1E";

    const string Muted = "#8E8E93";

    const string Paper = "#F7F5F2";

    const string Primary = "#512BD4";

    const string PrimaryDark = "#AC99EA";

    const string Secondary = "#DFD8F7";

    const string Tertiary = "#2B0B98";

    const string Magenta = "#D600AA";

    private static ComponentNode Note(string text) =>
        ForgeDsl.Label(ForgeDsl.Lit(text)).FontSize(16).TextColor(Muted);

    private static ComponentNode Tile(string color, string caption) =>
        ForgeDsl.VStack(
                ForgeDsl.BoxView().Color(color).HeightRequest(64).WidthRequest(64).CornerRadius(12),
                ForgeDsl.Label(ForgeDsl.Lit(caption)).FontSize(12).TextColor(Ink).HorizontalTextAlignment("Center"))
            .Spacing(8)
            .HorizontalOptions("Center");

    private static ComponentNode RowOfTiles() =>
        ForgeDsl.HStack(
                Tile(Primary, "One"),
                Tile(Magenta, "Two"),
                Tile(Tertiary, "Three"))
            .Spacing(16);

    private static ComponentNode PaperStack(params ComponentNode[] children) =>
        ForgeDsl.VStack(children).Spacing(16).Padding(24).BackgroundColor(Paper);

    private static ComponentNode Row() =>
        ForgeDsl.HStack(
                ForgeDsl.BoxView().Color(Primary).HeightRequest(40).WidthRequest(40).CornerRadius(8),
                ForgeDsl.Label("title").TextColor(Ink).FontSize(16).VerticalOptions("Center"))
            .Spacing(12)
            .Padding(16)
            .BackgroundColor(Paper);

    private static ComponentNode Node(string name)
    {
        return name switch
        {
            "page" => ForgeDsl.Page(
                    PaperStack(
                        Note("A page keeps one child."),
                        RowOfTiles()))
                .BackgroundColor(Paper)
                .Title("page"),
            "vStack" => PaperStack(
                ForgeDsl.Label(ForgeDsl.Lit("Vertical")).FontSize(22).TextColor(Ink),
                Note("Spacing puts each child on its own row."),
                RowOfTiles()),
            "hStack" => ForgeDsl.HStack(
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three"),
                    Tile(PrimaryDark, "Four"))
                .Spacing(12)
                .Padding(24)
                .BackgroundColor(Paper),
            "grid" => ForgeDsl.Grid(
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three"),
                    Tile(PrimaryDark, "Four"))
                .ColumnSpacing(16)
                .RowSpacing(16)
                .Padding(24)
                .BackgroundColor(Paper),
            "scrollView" => ForgeDsl.ScrollView(PaperStack(
                    Note("Scroll the column."),
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three"),
                    Tile(PrimaryDark, "Four")))
                .HeightRequest(240),
            "vScrollView" => ForgeDsl.VScrollView(PaperStack(
                    Note("Scroll down."),
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three")))
                .HeightRequest(220),
            "hScrollView" => ForgeDsl.HScrollView(
                    ForgeDsl.HStack(
                            Tile(Primary, "One"),
                            Tile(Magenta, "Two"),
                            Tile(Tertiary, "Three"),
                            Tile(PrimaryDark, "Four"),
                            Tile(Secondary, "Five"))
                        .Spacing(12)
                        .Padding(24))
                .HeightRequest(120)
                .BackgroundColor(Paper),
            _ => Frame(name),
        };
    }

    private static ComponentNode Frame(string name)
    {
        return name switch
        {
            "border" => ForgeDsl.Border(
                    PaperStack(
                        Note("Inside the stroke."),
                        RowOfTiles()))
                .Stroke(Primary)
                .StrokeThickness(1)
                .Padding(8)
                .Margin(24)
                .BackgroundColor(Paper),
            "contentView" => ForgeDsl.ContentView(
                    PaperStack(
                        Note("One child."),
                        Tile(Primary, "Hosted")))
                .Padding(8),
            "absoluteLayout" => ForgeDsl.AbsoluteLayout(
                    ForgeDsl.BoxView().Color(Primary).HeightRequest(72).WidthRequest(72).CornerRadius(16),
                    ForgeDsl.BoxView().Color(Magenta).HeightRequest(56).WidthRequest(56).CornerRadius(16).TranslationX(88).TranslationY(40),
                    ForgeDsl.BoxView().Color(Tertiary).HeightRequest(40).WidthRequest(120).CornerRadius(16).TranslationX(160).TranslationY(16))
                .HeightRequest(180)
                .Margin(24)
                .BackgroundColor(Paper),
            "flexLayout" => ForgeDsl.FlexLayout(
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three"),
                    Tile(PrimaryDark, "Four"))
                .Direction("Row")
                .Wrap("Wrap")
                .JustifyContent("SpaceBetween")
                .AlignItems("Center")
                .Padding(24)
                .BackgroundColor(Paper),
            "refreshView" => ForgeDsl.RefreshView(
                    PaperStack(
                        Note("Pull to refresh."),
                        Tile(Primary, "One"),
                        Tile(Magenta, "Two")))
                .HeightRequest(280),
            "collectionView" => ForgeDsl.CollectionView("rows", Row()).HeightRequest(280).BackgroundColor(Paper),
            "carouselView" => ForgeDsl.CarouselView("rows", Row()).HeightRequest(88).BackgroundColor(Paper),
            _ => Content(name),
        };
    }

    private static ComponentNode Content(string name)
    {
        return name switch
        {
            "label" => ForgeDsl.Label(ForgeDsl.Lit("label")).FontSize(22).Margin(24),
            "button" => ForgeDsl.Button(ForgeDsl.Lit("button")).TextColor("#FFFFFF").BackgroundColor(Primary).Margin(24, 8).MinimumHeightRequest(44),
            "image" => ForgeDsl.Image(ForgeDsl.Lit("")).HeightRequest(120).WidthRequest(120).BackgroundColor(Primary).Margin(24),
            "imageButton" => ForgeDsl.ImageButton(ForgeDsl.Lit("")).HeightRequest(44).BackgroundColor(Primary).Margin(24),
            "entry" => ForgeDsl.Entry(ForgeDsl.Lit("entry")).Placeholder("entry").Margin(24),
            "editor" => ForgeDsl.Editor(ForgeDsl.Lit("editor")).HeightRequest(120).Margin(24),
            "searchBar" => ForgeDsl.SearchBar(ForgeDsl.Lit("search")).Placeholder("searchBar").Margin(24),
            "checkBox" => ForgeDsl.CheckBox(ForgeDsl.Lit(true)).Color(Primary).Margin(24),
            "switch" => ForgeDsl.Switch(ForgeDsl.Lit(true)).ThumbColor("#FFFFFF").Margin(24),
            "slider" => ForgeDsl.Slider(ForgeDsl.Lit(0.4)).MinimumTrackColor(Primary).Margin(24),
            "stepper" => ForgeDsl.Stepper(ForgeDsl.Lit(2)).Margin(24),
            "datePicker" => ForgeDsl.DatePicker(ForgeDsl.Lit("")).Date("2026-12-06").Margin(24),
            "timePicker" => ForgeDsl.TimePicker(ForgeDsl.Lit("")).Time("09:30:00").Margin(24),
            "picker" => ForgeDsl.Picker(ForgeDsl.Lit("")).Title("picker").Margin(24),
            "radioButton" => ForgeDsl.RadioButton(ForgeDsl.Lit("radioButton")).Margin(24),
            "progressBar" => ForgeDsl.ProgressBar(ForgeDsl.Lit(0.6)).ProgressColor(Primary).Margin(24),
            "boxView" => ForgeDsl.BoxView().Color(Primary).HeightRequest(80).WidthRequest(80).CornerRadius(16).Margin(24),
            "activityIndicator" => ForgeDsl.ActivityIndicator().IsRunning(true).Color(Primary).HeightRequest(48).Margin(24),
            "graphicsView" => ForgeDsl.GraphicsView().HeightRequest(120).BackgroundColor(Secondary).Margin(24),
            "indicatorView" => ForgeDsl.IndicatorView().Count(4).IndicatorColor(Primary).HeightRequest(40).Margin(24),
            "webView" => ForgeDsl.WebView().HeightRequest(160).BackgroundColor(Paper).Margin(24),
            "hybridWebView" => ForgeDsl.HybridWebView().HeightRequest(160).BackgroundColor(Paper).Margin(24),
            _ => throw new InvalidOperationException($"'{name}' is not a catalog primitive."),
        };
    }
}
