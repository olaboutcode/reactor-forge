using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the url document.
/// A row reads href. A relative literal is resolved against the document address.
/// Sheet names the presentation. The host reports the address and does not load it.
/// </summary>
public static class GetUrlsEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    private const string Primary = "#512BD4";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/urls", Handle).WithName("GetUrls");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(UrlsDocument()));

    private static ForgeDocument UrlsDocument()
    {
        return ForgeDsl
            .Document("urls")
            .Page(
                "show",
                Page(),
                "Urls");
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
            Note("A url Navigate is reported by the host. The host does not load the document."),
            Heading("Path"),
            Note("Each button calls Navigate with the path href from that row. The caption is title, then href. One's href is https://example.com/one. Two's href is https://example.com/two. No presentation is set."),
            Rows(),
            Heading("Relative"),
            Note("Navigate takes the literal next. That url is relative. The document address is http://localhost:5257/urls, so the host receives http://localhost:5257/next."),
            Relative(),
            Heading("Sheet"),
            Note("Navigate takes the literal https://example.com/sheet and Presentation.Sheet. The host reports that address and that the action said sheet."),
            Sheet());
    }

    private static ComponentNode Rows()
    {
        return ForgeDsl
            .VStack(RowButton())
            .Items("rows")
            .Spacing(12);
    }

    private static ComponentNode RowButton()
    {
        return ForgeDsl
            .Button(ForgeDsl.Concat(
                ForgeDsl.Path("title"),
                ForgeDsl.Lit(" · "),
                ForgeDsl.Path("href")))
            .TextColor("#FFFFFF")
            .BackgroundColor(Primary)
            .MinimumHeightRequest(44)
            .CornerRadius(12)
            .On("tap", ForgeDsl.Navigate(ForgeDsl.Path("href")));
    }

    private static ComponentNode Relative() =>
        Button("Open next").On("tap", ForgeDsl.Navigate(ForgeDsl.Lit("next")));

    private static ComponentNode Sheet() =>
        Button("Open as a sheet").On("tap", ForgeDsl.Navigate(ForgeDsl.Lit("https://example.com/sheet"), Presentation.Sheet));

    private static ComponentNode Button(string caption)
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit(caption))
            .TextColor("#FFFFFF")
            .BackgroundColor(Primary)
            .MinimumHeightRequest(44)
            .CornerRadius(12);
    }

    private static ComponentNode Stack(params ComponentNode[] children)
    {
        return ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .VStart();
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
