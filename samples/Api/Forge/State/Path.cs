using ReactorForge.DSL;

namespace Api.Forge.State;

/// <summary>
/// State stores copied as the text Empty. Set writes the path source into copied.
/// </summary>
internal static class Path
{
    internal const string Version = "state-path";

    internal const string Title = "Path";

    internal const string Note = "State stores copied as the text Empty. The data document sets source to the text Copied. Set writes the path source into copied. The label reads the path state.copied.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/state/path", Handle).WithName("GetStatePath");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Value("state.copied"),
                ExampleViews.Button("Copy source").On("tap", ForgeDsl.Set("copied", ForgeDsl.Path("source"))))
            .State("copied", "Empty");
        return ExamplePage.Show(Version, Title, page);
    }
}
