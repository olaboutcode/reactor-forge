using ReactorForge.DSL;

namespace Server.Forge.KeepPosition;

/// <summary>
/// The first response is the caption One. Later responses wait eight seconds, then the caption switches between One and Two. list, name, and pages keep the same ids.
/// </summary>
internal static class Version
{
    internal const string Title = "KeepPosition";

    internal const string Note = "Open this screen, go back, and open it again. The stored page is shown at once. Scroll the list, focus the entry, and swipe the carousel before the caption changes. The second response waits eight seconds, then the caption switches between One and Two. list, name, and pages keep the same ids, so the scroll offset, the focus, and the visible index stay. The code box shows the first document.";

    internal const string Dsl = """
        ForgeDsl.VStack(
            ForgeDsl
                .Label(ForgeDsl.Lit("One"))
                .FontSize(22)
                .TextColor("#1C1C1E"),
            ForgeDsl
                .CollectionView(
                    ForgeDsl.Path("rows"),
                    ForgeDsl
                        .HStack(
                            ForgeDsl
                                .BoxView()
                                .Color("#512BD4")
                                .HeightRequest(40)
                                .WidthRequest(40)
                                .CornerRadius(8),
                            ForgeDsl
                                .Label(ForgeDsl.Path("title"))
                                .TextColor("#1C1C1E")
                                .FontSize(16)
                                .VerticalOptions(LayoutOptions.Center))
                        .Spacing(12)
                        .Padding(16)
                        .BackgroundColor("#F7F5F2"))
                .Id("list")
                .HeightRequest(240)
                .BackgroundColor("#F7F5F2"),
            ForgeDsl
                .Border(
                    ForgeDsl
                        .Entry(ForgeDsl.Lit("Ada"))
                        .Id("name")
                        .Placeholder("Name"))
                .Stroke("#8E8E93")
                .StrokeThickness(1)
                .StrokeCornerRadius(8)
                .Padding(12, 8)
                .BackgroundColor("#FFFFFF"),
            ForgeDsl
                .CarouselView(
                    ForgeDsl.Path("rows"),
                    ForgeDsl
                        .Label(ForgeDsl.Path("title"))
                        .FontSize(22)
                        .TextColor("#1C1C1E")
                        .Padding(16)
                        .HorizontalOptions(LayoutOptions.Center)
                        .VerticalOptions(LayoutOptions.Center))
                .Id("pages")
                .HeightRequest(88)
                .BackgroundColor("#F7F5F2"))
            .Spacing(16);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/keep-position")
            .Data(data);
        """;

    internal const string Data = """
        {
          "rows": [
            { "title": "Ada" },
            { "title": "Grace" },
            { "title": "Lin" },
            { "title": "Ida" },
            { "title": "Noor" },
            { "title": "Ruth" },
            { "title": "Joan" },
            { "title": "Cora" },
            { "title": "Mae" },
            { "title": "June" },
            { "title": "Rose" },
            { "title": "Nell" },
            { "title": "Vera" },
            { "title": "Lois" },
            { "title": "Enid" },
            { "title": "Faye" }
          ]
        }
        """;

    private static int _calls;

    internal static void Map(IEndpointRouteBuilder routes)
        => routes.MapGet("/keep-position", Show).WithName("GetKeepPosition");

    private static async Task<IResult> Show(CancellationToken cancellation)
    {
        // The count moves after the wait, so leaving during the wait does not skip a caption.
        if (Volatile.Read(ref _calls) > 0)
        {
            await Task.Delay(TimeSpan.FromSeconds(8), cancellation).ConfigureAwait(false);
        }

        var call = Interlocked.Increment(ref _calls);
        var caption = call % 2 == 1 ? "One" : "Two";
        return ExamplePage.Serve(Title, Note, Dsl, App, Data, Body(caption));
    }

    private static ComponentNode Body(string caption)
    {
        return ForgeDsl
            .VStack(ExampleViews.Literal(caption), List(), Field(), Slides())
            .Spacing(16);
    }

    private static ComponentNode List()
    {
        return ForgeDsl
            .CollectionView(ForgeDsl.Path("rows"), Catalog.CatalogViews.Row())
            .Id("list")
            .HeightRequest(240)
            .BackgroundColor(ExampleViews.Paper);
    }

    private static ComponentNode Field()
    {
        return ExampleViews.Field(
            ForgeDsl
                .Entry(ForgeDsl.Lit("Ada"))
                .Id("name")
                .Placeholder("Name"));
    }

    private static ComponentNode Slides()
    {
        return ForgeDsl
            .CarouselView(ForgeDsl.Path("rows"), Slide())
            .Id("pages")
            .HeightRequest(88)
            .BackgroundColor(ExampleViews.Paper);
    }

    private static ComponentNode Slide()
    {
        return ForgeDsl
            .Label(ForgeDsl.Path("title"))
            .FontSize(22)
            .TextColor(ExampleViews.Ink)
            .Padding(16)
            .HorizontalOptions(LayoutOptions.Center)
            .VerticalOptions(LayoutOptions.Center);
    }
}
