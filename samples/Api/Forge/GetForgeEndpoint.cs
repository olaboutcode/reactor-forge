using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns one document for a catalog primitive or the badge.
/// </summary>
public static class GetForgeEndpoint
{
    private static readonly HashSet<string> Names = new(
    [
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
        "indicatorView",
        "badge",
    ],
        StringComparer.Ordinal);

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/components/{name}", Handle).WithName("GetComponent");
    }

    private static IResult Handle(string? name, HttpRequest request)
    {
        return string.IsNullOrEmpty(name) || !Names.Contains(name)
            ? Results.NotFound()
            : Results.Ok(GetForgeResponse.From(Show(name, Node(name, $"{request.Scheme}://{request.Host}"))));
    }

    private static ForgeDocument Show(string name, ComponentNode root) =>
        ForgeDsl.Document("component-" + name).Page(
            "show",
            root,
            name);

    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Paper = "#F7F5F2";

    private const string Primary = "#512BD4";

    private const string PrimaryDark = "#AC99EA";

    private const string Secondary = "#DFD8F7";

    private const string Tertiary = "#2B0B98";

    private const string Magenta = "#D600AA";

    private static ComponentNode Mark(string text) =>
        ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Ink)
            .Padding(16, 12);

    private static ComponentNode Note(string text) =>
        ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Muted);

    private static ComponentNode Tile(string color, string caption) =>
        ForgeDsl
            .VStack(
                ForgeDsl
                    .BoxView()
                    .Color(color)
                    .HeightRequest(64)
                    .WidthRequest(64)
                    .CornerRadius(12),
                ForgeDsl
                    .Label(ForgeDsl.Lit(caption))
                    .FontSize(12)
                    .TextColor(Ink)
                    .HorizontalTextAlignment(TextAlignment.Center))
            .Spacing(8)
            .HorizontalOptions(LayoutOptions.Center);

    private static ComponentNode RowOfTiles() =>
        ForgeDsl.HStack(
                Tile(Primary, "One"),
                Tile(Magenta, "Two"),
                Tile(Tertiary, "Three"))
            .Spacing(16);

    private static ComponentNode PaperStack(params ComponentNode[] children) =>
        ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .BackgroundColor(Paper)
            .VStart();

    private static ComponentNode[] Placed() =>
    [
        ForgeDsl
            .BoxView()
            .Color(Primary)
            .HeightRequest(72)
            .WidthRequest(72)
            .CornerRadius(16),
        ForgeDsl
            .BoxView()
            .Color(Magenta)
            .HeightRequest(56)
            .WidthRequest(56)
            .CornerRadius(16)
            .TranslationX(88)
            .TranslationY(40),
        ForgeDsl
            .BoxView()
            .Color(Tertiary)
            .HeightRequest(40)
            .WidthRequest(120)
            .CornerRadius(16)
            .TranslationX(160)
            .TranslationY(16),
    ];

    private static ComponentNode Row() =>
        ForgeDsl
            .HStack(
                ForgeDsl
                    .BoxView()
                    .Color(Primary)
                    .HeightRequest(40)
                    .WidthRequest(40)
                    .CornerRadius(8),
                ForgeDsl
                    .Label("title")
                    .TextColor(Ink)
                    .FontSize(16)
                    .VerticalOptions(LayoutOptions.Center))
            .Spacing(12)
            .Padding(16)
            .BackgroundColor(Paper);

    private static ComponentNode Node(string name, string origin)
    {
        return name switch
        {
            "vStack" => PaperStack(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Vertical"))
                    .FontSize(22)
                    .TextColor(Ink),
                Note("Spacing puts each child on its own row."),
                Note("SafeAreaEdges is Container."),
                RowOfTiles())
                .SafeAreaEdges(SafeAreaEdges.Container),
            "hStack" => ForgeDsl
                .HStack(
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three"),
                    Tile(PrimaryDark, "Four"))
                .Spacing(12)
                .Padding(24)
                .BackgroundColor(Paper)
                .VStart(),
            "grid" => ForgeDsl
                .Grid(
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three"),
                    Tile(PrimaryDark, "Four"))
                .ColumnSpacing(16)
                .RowSpacing(16)
                .Padding(24)
                .BackgroundColor(Paper)
                .VStart(),
            _ => Scrolling(name, origin),
        };
    }

    private static ComponentNode Scrolling(string name, string origin)
    {
        return name switch
        {
            "scrollView" => ForgeDsl
                .ScrollView(PaperStack(
                    Note("Scroll the column."),
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three"),
                    Tile(PrimaryDark, "Four")))
                .HeightRequest(240)
                .VStart(),
            "vScrollView" => ForgeDsl
                .VScrollView(PaperStack(
                    Note("Scroll down."),
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three")))
                .HeightRequest(220)
                .VStart(),
            "hScrollView" => ForgeDsl
                .HScrollView(
                    ForgeDsl
                        .HStack(
                            Tile(Primary, "One"),
                            Tile(Magenta, "Two"),
                            Tile(Tertiary, "Three"),
                            Tile(PrimaryDark, "Four"),
                            Tile(Secondary, "Five"))
                        .Spacing(12)
                        .Padding(24))
                .HeightRequest(120)
                .BackgroundColor(Paper)
                .VStart(),
            _ => Frame(name, origin),
        };
    }

    private static ComponentNode Frame(string name, string origin)
    {
        return name switch
        {
            "border" => ForgeDsl
                .Border(
                    PaperStack(
                        Note("Inside the stroke."),
                        RowOfTiles()))
                .Stroke(Primary)
                .StrokeThickness(1)
                .StrokeShape(new RoundRectangle().CornerRadius(16))
                .StrokeDashArray(8, 4)
                .Padding(8)
                .Margin(24)
                .BackgroundColor(Paper)
                .VStart(),
            "contentView" => ForgeDsl
                .ContentView(
                    PaperStack(
                        Note("One child."),
                        Tile(Primary, "Hosted")))
                .Padding(8)
                .VStart(),
            "absoluteLayout" => ForgeDsl
                .AbsoluteLayout(Placed())
                .HeightRequest(180)
                .Margin(24)
                .BackgroundColor(Paper)
                .VStart(),
            "flexLayout" => ForgeDsl
                .FlexLayout(
                    Tile(Primary, "One"),
                    Tile(Magenta, "Two"),
                    Tile(Tertiary, "Three"),
                    Tile(PrimaryDark, "Four"))
                .Direction(FlexDirection.Row)
                .Wrap(FlexWrap.Wrap)
                .JustifyContent(FlexJustify.SpaceBetween)
                .AlignItems(FlexAlignItems.Center)
                .Padding(24)
                .BackgroundColor(Paper)
                .VStart(),
            "badge" => Badges(),
            _ => Repeating(name, origin),
        };
    }

    private static ComponentNode Repeating(string name, string origin)
    {
        return name switch
        {
            "refreshView" => ForgeDsl
                .RefreshView(
                    PaperStack(
                        Note("Pull to refresh."),
                        Tile(Primary, "One"),
                        Tile(Magenta, "Two")))
                .HeightRequest(280)
                .VStart(),
            "collectionView" => ForgeDsl
                .CollectionView("rows", Row())
                .Header(Mark("Rows"))
                .Footer(Mark("End"))
                .ItemsLayout(new VerticalGridItemsLayout(2))
                .HeightRequest(340)
                .BackgroundColor(Paper)
                .VStart(),
            "carouselView" => ForgeDsl
                .CarouselView("rows", Row())
                .HeightRequest(88)
                .BackgroundColor(Paper)
                .VStart(),
            _ => Content(name, origin),
        };
    }

    private static ComponentNode Field(ComponentNode input)
    {
        return ForgeDsl
            .Border(input)
            .Stroke(Muted)
            .StrokeThickness(1)
            .StrokeCornerRadius(8)
            .Padding(12, 8)
            .Margin(24)
            .BackgroundColor("#FFFFFF")
            .VStart();
    }

    private static ComponentNode Content(string name, string origin)
    {
        return name switch
        {
            "label" => ForgeDsl
                .Label(ForgeDsl.Lit("label"))
                .FontSize(22)
                .Margin(24)
                .VStart(),
            "button" => ForgeDsl
                .Button(ForgeDsl.Lit("button"))
                .ImageSource(origin + "/images/gallery_mark.jpg")
                .ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Top, 8))
                .TextColor("#FFFFFF")
                .BackgroundColor(Primary)
                .Margin(24, 8)
                .MinimumHeightRequest(88)
                .CornerRadius(12)
                .HStart()
                .VCenter(),
            "image" or "imageButton" => Picture(name, origin),
            "entry" => Field(
                ForgeDsl
                    .Entry(ForgeDsl.Lit("entry"))
                    .Placeholder("entry")),
            "editor" => Field(
                ForgeDsl
                    .Editor(ForgeDsl.Lit("editor"))
                    .HeightRequest(120)),
            "searchBar" => ForgeDsl
                .SearchBar(ForgeDsl.Lit("search"))
                .Placeholder("searchBar")
                .Margin(24)
                .VStart(),
            "checkBox" => ForgeDsl
                .CheckBox(ForgeDsl.Lit(value: true))
                .Color(Primary)
                .Margin(24)
                .HStart()
                .VStart(),
            "switch" => ForgeDsl
                .Switch(ForgeDsl.Lit(value: true))
                .ThumbColor("#FFFFFF")
                .Margin(24)
                .HStart()
                .VStart(),
            "slider" => ForgeDsl
                .Slider(ForgeDsl.Lit(0.4))
                .MinimumTrackColor(Primary)
                .Margin(24)
                .VStart(),
            _ => Input(name),
        };
    }

    private static ComponentNode Picture(string name, string origin)
    {
        return name switch
        {
            "image" => ForgeDsl
                .Image(ForgeDsl.Lit(origin + "/images/gallery_flower.jpg"))
                .Aspect(Aspect.AspectFit)
                .HeightRequest(160)
                .WidthRequest(160)
                .Margin(24)
                .HStart()
                .VStart(),
            _ => ForgeDsl
                .ImageButton(ForgeDsl.Lit(origin + "/images/gallery_disc.jpg"))
                .Aspect(Aspect.AspectFit)
                .HeightRequest(88)
                .WidthRequest(88)
                .Margin(24)
                .HStart()
                .VStart(),
        };
    }

    private static ComponentNode Pickers(string name)
    {
        return name switch
        {
            "datePicker" => ForgeDsl
                .DatePicker(ForgeDsl.Lit(""))
                .HeightRequest(44)
                .Date("2026-12-06")
                .Margin(24)
                .VStart(),
            "timePicker" => ForgeDsl
                .TimePicker(ForgeDsl.Lit(""))
                .HeightRequest(44)
                .Time("09:30:00")
                .Margin(24)
                .VStart(),
            _ => ForgeDsl
                .Picker(ForgeDsl.Lit("One"))
                .Items("choices")
                .ItemDisplayBinding(".")
                .HeightRequest(44)
                .Title("picker")
                .Margin(24)
                .VStart(),
        };
    }

    private static ComponentNode Input(string name)
    {
        return name switch
        {
            "stepper" => ForgeDsl
                .Stepper(ForgeDsl.Lit(2))
                .Margin(24)
                .HStart()
                .VStart(),
            "datePicker" or "timePicker" or "picker" => Pickers(name),
            "radioButton" => ForgeDsl
                .RadioButton(ForgeDsl.Lit("radioButton"))
                .Margin(24)
                .HStart()
                .VStart(),
            "progressBar" => ForgeDsl
                .ProgressBar(ForgeDsl.Lit(0.6))
                .ProgressColor(Primary)
                .Margin(24)
                .VStart(),
            "boxView" => ForgeDsl
                .BoxView()
                .Color(Primary)
                .HeightRequest(80)
                .WidthRequest(120)
                .CornerRadius(28, 0, 0, 28)
                .Visual(VisualMarker.Default)
                .Margin(24)
                .HStart()
                .VStart(),
            "activityIndicator" => ForgeDsl
                .ActivityIndicator()
                .IsRunning(true)
                .Color(Primary)
                .HeightRequest(48)
                .Margin(24)
                .HStart()
                .VStart(),
            "indicatorView" => ForgeDsl
                .IndicatorView()
                .Count(4)
                .IndicatorTemplate(ForgeDsl
                    .BoxView()
                    .Color(Primary)
                    .WidthRequest(12)
                    .HeightRequest(12)
                    .CornerRadius(8, 0, 8, 0))
                .HeightRequest(40)
                .Margin(24)
                .HStart()
                .VStart(),
            _ => throw new InvalidOperationException($"'{name}' is not a catalog primitive."),
        };
    }

    private static ComponentNode Badges()
    {
        return ForgeDsl.ScrollView(
            ForgeDsl.VStack(
                Note("The app draws each badge from the properties on that node.").Margin(
                    24,
                    24,
                    24,
                    0),
                Badge(
                    ForgeDsl.Path("item.tag"),
                    ForgeDsl.Lit(value: true),
                    ForgeDsl.Lit(2),
                    "Pinned",
                    ForgeDsl.Path("item.caption"),
                    24,
                    16,
                    24,
                    8,
                    child: true),
                Badge(
                    ForgeDsl.Lit("Later"),
                    ForgeDsl.Lit(value: false),
                    ForgeDsl.Lit(5),
                    "Queued",
                    ForgeDsl.Lit("Afternoon"),
                    24,
                    8,
                    24,
                    24,
                    child: false))
            .Spacing(0))
        .BackgroundColor(Paper);
    }

    private static ComponentNode Badge(
        Expr value,
        Expr featured,
        Expr count,
        string note,
        Expr caption,
        double left,
        double top,
        double right,
        double bottom,
        bool child)
    {
        var node = ForgeDsl
            .Component("badge")
            .Value(value)
            .Property("featured", featured)
            .Property("count", count)
            .Property("note", note)
            .Property("caption", caption)
            .Margin(
                left,
                top,
                right,
                bottom)
            .Property(
                "shadow",
                ForgeDsl
                    .Object()
                    .Set("brush", "#000000")
                    .Set(
                        "offset",
                        ForgeDsl
                            .Object()
                            .Set("x", 0)
                            .Set("y", 6))
                    .Set("radius", 12)
                    .Set("opacity", 0.16));
        return child
            ? node.With(
                ForgeDsl
                    .Label(ForgeDsl.Lit("Child from the document"))
                    .FontSize(12)
                    .TextColor(Muted))
            : node;
    }
}
