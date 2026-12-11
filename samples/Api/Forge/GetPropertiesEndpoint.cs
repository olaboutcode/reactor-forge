using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the property document.
/// FontSize, TextColor, and IsVisible are expressions on a label.
/// Corner radius, visual, picker text, collection slots, and the indicator template are typed values.
/// A literal property is converted once. A path stays an expression.
/// </summary>
public static class GetPropertiesEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Primary = "#512BD4";

    private const string Paper = "#F7F5F2";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/properties", Handle).WithName("GetProperties");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(PropertiesDocument()));

    private static ForgeDocument PropertiesDocument()
    {
        return ForgeDsl
            .Document("properties")
            .Page(
                "show",
                Page(),
                "Properties");
    }

    private static ComponentNode Page()
    {
        return ForgeDsl
            .ScrollView(Body())
            .VFill()
            .State("shown", true);
    }

    private static ComponentNode Body()
    {
        return Stack(
            Note("A literal property is converted once. A path stays an expression and is read again when the page renders."),
            Heading("FontSize"),
            Note("FontSize on the large label is the path size, not a literal. The data document sets size to the number 28. The line under this sentence is that path."),
            Value("size"),
            Sized(),
            Heading("TextColor"),
            Note("TextColor on the colored label is the path ink, not a literal. The data document sets ink to the text #512BD4. The line under this sentence is that path."),
            Value("ink"),
            Colored(),
            Heading("IsVisible"),
            Note("IsVisible on the last label is the path state.shown. State stores shown as the boolean true. Set writes Not of that path. The first tap stores false and hides the label. The next tap stores true and shows it again."),
            Value("state.shown"),
            Button("Flip shown").On("tap", ForgeDsl.Set("shown", ForgeDsl.Not(ForgeDsl.Path("state.shown")))),
            Visible(),
            Heading("Corner radius"),
            Note("CornerRadius on the box is DistinctCorners. topLeft is 28, topRight is 0, bottomLeft is 0, and bottomRight is 28. The top left corner and the bottom right corner are round. The other two corners are square. Visual is Default."),
            Corners(),
            Heading("Picker"),
            Note("ItemDisplayBinding is the path on each item. The items path is cities. The data document sets cities to Kigali, Paris, and Nairobi. Each item is text, so the path is a dot, and the picker shows that text. The value is Kigali."),
            Cities(),
            Heading("Collection"),
            Note("Header is the label Rows. Footer is the label End. The items path is rows. The data document sets rows to One, Two, and Three. Each row shows that title."),
            Listed(),
            Heading("Empty"),
            Note("The items path is none. The data document sets none to an empty array. EmptyView is the label None, so that label is what the collection shows."),
            Empty(),
            Heading("Indicator"),
            Note("IndicatorTemplate is a box. Count is 4, so the view draws four boxes. CornerRadius on each box is DistinctCorners. topLeft is 8, topRight is 0, bottomLeft is 8, and bottomRight is 0."),
            Marks());
    }

    private static ComponentNode Sized()
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit("Drawn at the path size."))
            .TextColor(Ink)
            .FontSize(ForgeDsl.Path("size"));
    }

    private static ComponentNode Colored()
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit("Drawn in the path color."))
            .FontSize(22)
            .TextColor(ForgeDsl.Path("ink"));
    }

    private static ComponentNode Visible()
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit("Visible while state.shown is true."))
            .FontSize(22)
            .TextColor(Ink)
            .IsVisible(ForgeDsl.Path("state.shown"));
    }

    private static ComponentNode Corners()
    {
        return ForgeDsl
            .BoxView()
            .Color(Primary)
            .HeightRequest(80)
            .WidthRequest(160)
            .CornerRadius(new DistinctCorners(28, 0, 0, 28))
            .Visual(VisualKind.Default)
            .HStart();
    }

    private static ComponentNode Cities()
    {
        return ForgeDsl
            .Picker(ForgeDsl.Lit("Kigali"))
            .Items("cities")
            .ItemDisplayBinding(".")
            .Title("City")
            .HeightRequest(44);
    }

    private static ComponentNode Listed()
    {
        return ForgeDsl
            .CollectionView("rows", Title())
            .Header(Heading("Rows"))
            .Footer(Note("End"))
            .HeightRequest(240)
            .BackgroundColor(Paper);
    }

    private static ComponentNode Empty()
    {
        return ForgeDsl
            .CollectionView("none", Title())
            .EmptyView(ForgeDsl.Label(ForgeDsl.Lit("None")).FontSize(22).TextColor(Ink))
            .HeightRequest(72)
            .BackgroundColor(Paper);
    }

    private static ComponentNode Marks()
    {
        return ForgeDsl
            .IndicatorView()
            .Count(4)
            .IndicatorTemplate(ForgeDsl
                .BoxView()
                .Color(Primary)
                .WidthRequest(12)
                .HeightRequest(12)
                .CornerRadius(new DistinctCorners(8, 0, 8, 0)))
            .HeightRequest(40)
            .HStart();
    }

    private static ComponentNode Title()
    {
        return ForgeDsl
            .Label("title")
            .FontSize(22)
            .TextColor(Ink)
            .Padding(16, 8);
    }

    private static ComponentNode Stack(params ComponentNode[] children)
    {
        return ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .VStart();
    }

    private static ComponentNode Button(string caption)
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit(caption))
            .TextColor("#FFFFFF")
            .BackgroundColor(Primary)
            .MinimumHeightRequest(44)
            .CornerRadius(12);
    }

    private static ComponentNode Value(string path)
    {
        return ForgeDsl
            .Label(path)
            .FontSize(22)
            .TextColor(Ink);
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
