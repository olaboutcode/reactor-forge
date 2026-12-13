using ReactorForge.DSL;

namespace Api.Forge.Async;

/// <summary>
/// The view stays on Loading until the callback returns title, city, and note.
/// </summary>
internal static class Callback
{
    internal const string Version = "async";

    internal const string Title = "Async";

    internal const string Note = "Data on this page is a callback. The view stays on Loading until the callback returns. The callback reads the data document at /async/data. title is the text One. city is the text Kigali. note is the text Returned by the callback.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl.Label(ForgeDsl.Lit("Title")).FontSize(16),
            ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("City")).FontSize(16),
            ForgeDsl.Label(ForgeDsl.Path("city")).FontSize(22),
            ForgeDsl.Label(ForgeDsl.Lit("Note")).FontSize(16),
            ForgeDsl.Label(ForgeDsl.Path("note")).FontSize(22));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/async")
            .Data(async cancellation =>
            {
                var body = await client.GetStringAsync(
                    "http://localhost:5257/async/data",
                    cancellation);
                return JsonNode.Parse(body);
            });
        """;

    private const string Data = """
        {
          "title": "One",
          "city": "Kigali",
          "note": "Returned by the callback."
        }
        """;

    internal static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/async", () => ExamplePage.Serve(Version, Title, Note, Dsl, App, Body())).WithName("GetAsync");
        routes.MapGet("/async/data", () => Results.Text(Data, "application/json")).WithName("GetAsyncData");
    }

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
                ExampleViews.Heading("Title"),
                ExampleViews.Value("title"),
                ExampleViews.Heading("City"),
                ExampleViews.Value("city"),
                ExampleViews.Heading("Note"),
                ExampleViews.Value("note"))
            .Spacing(16);
    }
}
