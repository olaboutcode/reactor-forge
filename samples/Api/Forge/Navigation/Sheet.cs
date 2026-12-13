using ReactorForge.DSL;

namespace Api.Forge.Navigation;

/// <summary>
/// A tap presents the arrived page as a sheet. Back dismisses it.
/// </summary>
internal static class Sheet
{
    internal const string Version = "navigation-sheet";

    internal const string Dsl = """
        ForgeDsl
            .Document("navigation-sheet")
            .Page(
                "show",
                ForgeDsl
                    .Button(ForgeDsl.Lit("Sheet"))
                    .On("tap", ForgeDsl.Navigate(
                        "sheet",
                        Presentation.Sheet)),
                "Sheet")
            .Page(
                "sheet",
                ForgeDsl
                    .Button(ForgeDsl.Lit("Back"))
                    .On("tap", ForgeDsl.Back()),
                "Sheet");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/navigation/sheet")
            .Page("show")
            .OnNavigation(navigation =>
            {
                if (navigation is ShowPage page
                    && page.Presentation is Presentation.Sheet)
                {
                    Present(page.Page);
                }
                else if (navigation is GoBack)
                {
                    Close();
                }
            });
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/navigation/sheet", Handle).WithName("GetNavigationSheet");

    private static IResult Handle()
    {
        return ExamplePage.Ok(
            ForgeDsl
                .Document(Version)
                .Page("show", Show(), "Sheet")
                .Page("sheet", Arrived(), "Sheet"));
    }

    private static ComponentNode Show()
    {
        return ExampleViews.Stack(
            ExampleViews.Note("A tap names a page. The host presents it as a sheet."),
            ExampleViews.Code(Dsl, App),
            ExampleViews.Button("Sheet").On("tap", ForgeDsl.Navigate("sheet", Presentation.Sheet)));
    }

    private static ComponentNode Arrived()
    {
        return ExampleViews.Stack(
            ExampleViews.Note("This page is a sheet."),
            ExampleViews.Button("Back").On("tap", ForgeDsl.Back()));
    }
}
