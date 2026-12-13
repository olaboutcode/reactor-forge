using ReactorForge.DSL;

namespace Api.Forge.Commands;

/// <summary>
/// Submit sends greeting. The entry id is that key, and the label reads it.
/// </summary>
internal static class Submit
{
    internal const string Version = "commands-submit";

    internal const string Title = "Submit";

    internal const string Note = "Submit sends greeting. The entry id is that key, and the label reads it.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/commands/submit", Handle).WithName("GetCommandsSubmit");

    private static IResult Handle()
    {
        var page = ExamplePage
            .Scroll(
                ExampleViews.Note(Note),
                ExampleViews.Value("state.greeting"),
                ExampleViews.Field(
                    ForgeDsl
                        .Entry("greeting")
                        .Id("greeting")
                        .Placeholder("Greeting")),
                ExampleViews.Button("Submit").On("submit", ForgeDsl.Submit("greeting", "greeting")))
            .State("greeting", "");
        return ExamplePage.Show(Version, Title, page);
    }
}
