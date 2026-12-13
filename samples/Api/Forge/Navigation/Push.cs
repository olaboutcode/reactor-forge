using ReactorForge.DSL;

namespace Api.Forge.Navigation;

/// <summary>
/// A tap pushes the arrived page. Back pops it.
/// </summary>
internal static class Push
{
    internal const string Version = "navigation-push";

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
            ExampleViews.Button("Push").On("tap", ForgeDsl.Navigate("pushed", Presentation.Push)));
    }

    private static ComponentNode Arrived(string text)
    {
        return ExampleViews.Stack(
            ExampleViews.Note(text),
            ExampleViews.Button("Back").On("tap", ForgeDsl.Back()));
    }
}
