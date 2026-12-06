using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>Returns the home document, a rearranged version of it, and the detail document.</summary>
public static class GetForgeEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/forge", Handle).WithName("GetForge");
        routes.MapGet("/detail", HandleDetail).WithName("GetDetail");
    }

    private static GetForgeResponse Handle([AsParameters] GetForgeRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var arranged = string.Equals(request.Version, "2026-12-06.1", StringComparison.Ordinal);
        return GetForgeResponse.From(arranged ? Arranged() : Home());
    }

    private static GetForgeResponse HandleDetail() => GetForgeResponse.From(Detail());

    private static ForgeDocument Home() => Document("2026-12-04.1", Body("Home", LayoutButton("forge?version=2026-12-06.1"), OpenButton()));

    private static ForgeDocument Arranged() => Document("2026-12-06.1", Body("Home", OpenButton(), LayoutButton("forge")));

    private static ForgeDocument Document(string version, ComponentNode home)
    {
        return ForgeDsl.Document(version)
            .Screen("home", home)
            .Screen("player", Player());
    }

    private static ComponentNode LayoutButton(string url) => Command("Layout").On("tap", ForgeDsl.Navigate(ForgeDsl.Lit(url)));

    private static ComponentNode OpenButton() => Command("Open").On("tap", ForgeDsl.Navigate("player"));

    private static ComponentNode Command(string caption)
    {
        return ForgeDsl.Button(ForgeDsl.Lit(caption))
            .TextColor("#000000")
            .BackgroundColor("#6FCF97")
            .Margin(24, 8)
            .MinimumHeightRequest(44);
    }

    private static ComponentNode Heading(string title)
    {
        return ForgeDsl.Label(ForgeDsl.Lit(title))
            .FontSize(34)
            .TextColor("#000000")
            .HorizontalOptions("Fill")
            .HorizontalTextAlignment("Center");
    }

    private static ComponentNode Body(string title, params ComponentNode[] actions)
    {
        var children = new ComponentNode[actions.Length + 1];
        children[0] = Heading(title);
        actions.CopyTo(children, 1);
        return ForgeDsl.Page(
                ForgeDsl.VStack(children)
                    .Spacing(16)
                    .Padding(24)
                    .VerticalOptions("Center")
                    .HorizontalOptions("Fill"))
            .BackgroundColor("#FFFFFF");
    }

    private static ComponentNode Player()
    {
        return Body(
            "Player",
            Command("Back").On("tap", ForgeDsl.Back()),
            Command("Detail").On("tap", ForgeDsl.Navigate(ForgeDsl.Lit("detail"))));
    }

    private static ForgeDocument Detail()
    {
        return ForgeDsl.Document("2026-12-06.2")
            .Screen("detail", Body("Detail", Command("Back").On("tap", ForgeDsl.Back())));
    }
}
