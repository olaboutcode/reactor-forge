using ReactorForge.DSL;

namespace Api.Forge.Urls;

/// <summary>
/// Navigate takes the literal next. That url is relative. It resolves against the document address, and the host receives that absolute url.
/// </summary>
internal static class Relative
{
    internal const string Version = "urls-relative";

    internal const string Title = "Relative";

    internal const string Note = "Navigate takes the literal next. That url is relative. It resolves against the document address, and the host receives that absolute url.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/urls/relative", () => ExamplePage.Stack(Version, Title, Note, Body())).WithName("GetUrlsRelative");

    private static ComponentNode Body() => ExampleViews.Button("Open next").On("tap", ForgeDsl.Navigate(ForgeDsl.Lit("next")));
}
