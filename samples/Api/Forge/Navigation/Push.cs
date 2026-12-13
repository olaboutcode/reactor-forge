using ReactorForge.DSL;

namespace Api.Forge.Navigation;

/// <summary>
/// A tap pushes the arrived page. Back pops it.
/// </summary>
internal static class Push
{
    internal const string Version = "navigation-push";

    internal const string Dsl = """
        ForgeDsl
            .Document("navigation-push")
            .Page(
                "show",
                ForgeDsl
                    .Button(ForgeDsl.Lit("Push"))
                    .On("tap", ForgeDsl.Navigate(
                        "pushed",
                        Presentation.Push)),
                "Push")
            .Page(
                "pushed",
                ForgeDsl
                    .Button(ForgeDsl.Lit("Back"))
                    .On("tap", ForgeDsl.Back()),
                "Pushed");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/navigation/push")
            .Page("show")
            .OnNavigation(navigation =>
            {
                if (navigation is ShowPage page)
                {
                    Push(page.Page);
                }
                else if (navigation is GoBack)
                {
                    Close();
                }
            });
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/navigation/push", Handle).WithName("GetNavigationPush");

    private static IResult Handle()
    {
        return ExamplePage.Ok(
            ForgeDsl
                .Document(Version)
                .Page("show", Show(), "Push")
                .Page("pushed", Arrived("This page was pushed."), "Pushed"));
    }

    private static ComponentNode Show()
    {
        return ExampleViews.Stack(
            ExampleViews.Note("A tap names a page. The host pushes it."),
            ExampleViews.Code(Dsl, App),
            ExampleViews.Button("Push").On("tap", ForgeDsl.Navigate("pushed", Presentation.Push)));
    }

    private static ComponentNode Arrived(string text)
    {
        return ExampleViews.Stack(
            ExampleViews.Note(text),
            ExampleViews.Button("Back").On("tap", ForgeDsl.Back()));
    }
}
