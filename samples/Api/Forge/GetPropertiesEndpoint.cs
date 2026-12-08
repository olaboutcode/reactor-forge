using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the property document.
/// FontSize, TextColor, and IsVisible are expressions on a label.
/// A literal property is converted once. A path stays an expression.
/// </summary>
public static class GetPropertiesEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Primary = "#512BD4";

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
            Visible());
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
