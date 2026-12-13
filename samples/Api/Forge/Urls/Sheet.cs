using ReactorForge.DSL;

namespace Api.Forge.Urls;

/// <summary>
/// Navigate takes the literal https://example.com/sheet and Presentation.Sheet. The host reports that address and that the action said sheet.
/// </summary>
internal static class Sheet
{
    internal const string Version = "urls-sheet";

    internal const string Title = "Sheet";

    internal const string Note = "Navigate takes the literal https://example.com/sheet and Presentation.Sheet. The host reports that address and that the action said sheet.";

    internal const string Dsl = """
        ForgeDsl
            .Button(ForgeDsl.Lit("Open as a sheet"))
            .On(
                "tap",
                ForgeDsl.Navigate(
                    ForgeDsl.Lit("https://example.com/sheet"),
                    Presentation.Sheet));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/urls/sheet")
            .OnNavigation(navigation =>
            {
                if (navigation is OpenUrl open)
                {
                    Report(open.Url, open.Presentation);
                }
            });
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/urls/sheet", () => ExamplePage.Stack(Version, Title, Note, Dsl, App, Body())).WithName("GetUrlsSheet");

    private static ComponentNode Body() => ExampleViews.Button("Open as a sheet").On("tap", ForgeDsl.Navigate(ForgeDsl.Lit("https://example.com/sheet"), Presentation.Sheet));
}
