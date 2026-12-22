using ReactorForge.DSL;

namespace Server.Forge.Urls;

/// <summary>
/// Each button calls Navigate with the path href from that row.
/// </summary>
internal static class Path
{
    internal const string Title = "Path";

    internal const string Note = "Each button calls Navigate with the path href from that row. The caption is title, then href. One's href is https://example.com/one. Two's href is https://example.com/two. No presentation is set.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Button(ForgeDsl.Concat(
                        ForgeDsl.Path("title"),
                        ForgeDsl.Lit(" · "),
                        ForgeDsl.Path("href")))
                    .On("tap", ForgeDsl.Navigate(ForgeDsl.Path("href"))))
            .Items(ForgeDsl.Path("rows"))
            .Spacing(12);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/urls/path")
            .Data(data)
            .OnNavigation(navigation =>
            {
                if (navigation is OpenUrl open)
                {
                    Report(open.Url);
                }
            });
        """;

    internal const string Data = """
        {
          "rows": [
            { "title": "One", "href": "https://example.com/one" },
            { "title": "Two", "href": "https://example.com/two" }
          ]
        }
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/urls/path", () => ExamplePage.Stack(Title, Note, Dsl, App, Data, Body())).WithName("GetUrlsPath");

    private static ComponentNode Body()
        => ForgeDsl.VStack(Row()).Items(ForgeDsl.Path("rows")).Spacing(12);

    private static ComponentNode Row()
        => ForgeDsl
            .Button(ForgeDsl.Concat(
                ForgeDsl.Path("title"),
                ForgeDsl.Lit(" · "),
                ForgeDsl.Path("href")))
            .TextColor(ExampleViews.White)
            .BackgroundColor(ExampleViews.Primary)
            .MinimumHeightRequest(44)
            .CornerRadius(12)
            .On("tap", ForgeDsl.Navigate(ForgeDsl.Path("href")));
}
