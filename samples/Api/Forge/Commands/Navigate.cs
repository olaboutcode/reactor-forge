using ReactorForge.DSL;

namespace Api.Forge.Commands;

/// <summary>
/// Navigate opens a page in this document, or a url. Back pops.
/// </summary>
internal static class Navigate
{
    internal const string Version = "commands-navigate";

    internal const string Dsl = """
        ForgeDsl
            .Button(ForgeDsl.Lit("Open arrived"))
            .On("tap", ForgeDsl.Navigate("arrived"));

        ForgeDsl
            .Button(ForgeDsl.Lit("Open a url"))
            .On(
                "tap",
                ForgeDsl.Navigate(
                    ForgeDsl.Lit("https://example.com/commands")));

        ForgeDsl
            .Button(ForgeDsl.Lit("Back"))
            .On("tap", ForgeDsl.Back());
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/commands/navigate")
            .OnNavigation(navigation =>
            {
                switch (navigation)
                {
                    case ShowPage page:
                        Open(page.Page);
                        break;
                    case OpenUrl open:
                        Report(open.Url);
                        break;
                    case GoBack:
                        Close();
                        break;
                }
            });
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/commands/navigate", Handle).WithName("GetCommandsNavigate");

    private static IResult Handle()
    {
        return ExamplePage.Ok(
            ForgeDsl
                .Document(Version)
                .Page("show", Show(), "Navigate")
                .Page("arrived", Arrived(), "Arrived"));
    }

    private static ComponentNode Show()
    {
        return ExampleViews.Stack(
            ExampleViews.Note("Navigate opens a page in this document, or a url. The host performs it."),
            ExampleViews.Code(Dsl, App),
            ExampleViews.Button("Open arrived").On("tap", ForgeDsl.Navigate("arrived")),
            ExampleViews.Button("Open a url").On("tap", ForgeDsl.Navigate(ForgeDsl.Lit("https://example.com/commands"))),
            ExampleViews.Button("Back").On("tap", ForgeDsl.Back()));
    }

    private static ComponentNode Arrived()
    {
        return ExampleViews.Stack(
            ExampleViews.Note("Navigate opened this page."),
            ExampleViews.Button("Back").On("tap", ForgeDsl.Back()));
    }
}
