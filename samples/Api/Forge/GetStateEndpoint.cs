using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the state document.
/// State stores a boolean, a number, and a text value.
/// Set writes Not of ready, Add of count, and the path source.
/// </summary>
public static class GetStateEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Primary = "#512BD4";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/state", Handle).WithName("GetState");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(StateDocument()));

    private static ForgeDocument StateDocument()
    {
        return ForgeDsl
            .Document("state")
            .Page(
                "show",
                Page(),
                "State");
    }

    private static ComponentNode Page()
    {
        return ForgeDsl
            .ScrollView(Body())
            .VFill()
            .State("ready", false)
            .State("count", 1.0)
            .State("copied", "Empty");
    }

    private static ComponentNode Body()
    {
        return Stack(
            Note("State on this page stores the initial values. A path that starts with state reads that bag. Set writes one key, and the label renders again."),
            Heading("Boolean"),
            Note("State stores ready as the boolean false. The label reads the path state.ready. Set writes Not of that path, so the first tap stores true and the next tap stores false."),
            Value("state.ready"),
            Button("Flip ready").On("tap", ForgeDsl.Set("ready", ForgeDsl.Not(ForgeDsl.Path("state.ready")))),
            Heading("Number"),
            Note("State stores count as the number 1. The label reads the path state.count. Set writes Add of that path and the literal 1, so each tap stores the next number."),
            Value("state.count"),
            Button("Add 1").On("tap", ForgeDsl.Set("count", ForgeDsl.Add(ForgeDsl.Path("state.count"), ForgeDsl.Lit(1)))),
            Heading("Path"),
            Note("State stores copied as the text Empty. The data document sets source to the text Copied. Set writes the path source into copied. The label reads the path state.copied."),
            Value("state.copied"),
            Button("Copy source").On("tap", ForgeDsl.Set("copied", ForgeDsl.Path("source"))));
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
