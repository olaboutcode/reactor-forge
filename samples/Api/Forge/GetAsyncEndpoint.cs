using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the async document and the data document its callback reads.
/// The view stays on Loading until the callback returns title, city, and note.
/// </summary>
public static class GetAsyncEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Data = """
        {
          "title": "One",
          "city": "Kigali",
          "note": "Returned by the callback."
        }
        """;

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/async", Handle).WithName("GetAsync");
        routes.MapGet("/async/data", DataHandle).WithName("GetAsyncData");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(AsyncDocument()));

    private static IResult DataHandle() => Results.Text(Data, "application/json");

    private static ForgeDocument AsyncDocument()
    {
        return ForgeDsl
            .Document("async")
            .Page(
                "show",
                Page(),
                "Async");
    }

    private static ComponentNode Page()
    {
        return ForgeDsl
            .ScrollView(Body())
            .VFill();
    }

    private static ComponentNode Body()
    {
        return Stack(
            Note("Data on this page is a callback. The view stays on Loading until the callback returns. The callback reads http://localhost:5257/async/data. title is the text One. city is the text Kigali. note is the text Returned by the callback."),
            Heading("Title"),
            Value("title"),
            Heading("City"),
            Value("city"),
            Heading("Note"),
            Value("note"));
    }

    private static ComponentNode Stack(params ComponentNode[] children)
    {
        return ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .VStart();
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
