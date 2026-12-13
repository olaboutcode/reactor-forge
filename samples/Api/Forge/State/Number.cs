using ReactorForge.DSL;

namespace Api.Forge.State;

/// <summary>
/// State stores count as the number 1. Set writes Add of that path and the literal 1.
/// </summary>
internal static class Number
{
    internal const string Version = "state-number";

    internal const string Title = "Number";

    internal const string Note = "State stores count as the number 1. The label reads the path state.count. Set writes Add of that path and the literal 1, so each tap stores the next number.";

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/state/number", Handle).WithName("GetStateNumber");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Value("state.count"),
                ExampleViews.Button("Add 1").On("tap", ForgeDsl.Set("count", ForgeDsl.Add(ForgeDsl.Path("state.count"), ForgeDsl.Lit(1)))))
            .State("count", 1.0);
        return ExamplePage.Show(Version, Title, page);
    }
}
