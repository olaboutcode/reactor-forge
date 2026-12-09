using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the navigation document. Its pages are opened with push and sheet.
/// </summary>
public static class GetNavigationEndpoint
{
    private const string Muted = "#8E8E93";

    private const string Primary = "#512BD4";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/navigation", Handle).WithName("GetNavigation");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(NavigationDocument()));

    private static ForgeDocument NavigationDocument()
    {
        return ForgeDsl
            .Document("navigation")
            .Page(
                "show",
                Menu(),
                "Navigation")
            .Page(
                "pushed",
                Arrived("This page was pushed."),
                "Pushed")
            .Page(
                "sheet",
                Arrived("This page is a sheet."),
                "Sheet");
    }

    private static ComponentNode Menu()
    {
        return ForgeDsl
            .VStack(
                Note("A tap names a page. The host pushes it, or presents it as a sheet."),
                ActionButton(
                    "Push",
                    "pushed",
                    Presentation.Push),
                ActionButton(
                    "Sheet",
                    "sheet",
                    Presentation.Sheet))
            .Spacing(16)
            .Padding(24)
            .VStart();
    }

    private static ComponentNode Arrived(string text)
    {
        return ForgeDsl
            .VStack(
                Note(text),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Back"))
                    .TextColor("#FFFFFF")
                    .BackgroundColor(Primary)
                    .MinimumHeightRequest(44)
                    .CornerRadius(12)
                    .On("tap", ForgeDsl.Back()))
            .Spacing(16)
            .Padding(24)
            .VStart();
    }

    private static ComponentNode ActionButton(string caption, string page, Presentation presentation)
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit(caption))
            .TextColor("#FFFFFF")
            .BackgroundColor(Primary)
            .MinimumHeightRequest(44)
            .CornerRadius(12)
            .On("tap", ForgeDsl.Navigate(page, presentation));
    }

    private static ComponentNode Note(string text) =>
        ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Muted);
}
