using ReactorForge.DSL;

namespace Server.Forge.State;

/// <summary>
/// State stores count as a number and open as a bool. Toggle flips open, and that change adds 1 to count.
/// </summary>
internal static class Counter
{
    internal const string Title = "Counter";

    internal const string Note = "State stores count as a number and open as a bool. Increment adds 1. Toggle flips open, and the trigger on open increments count.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Path("state.count"))
                    .FontSize(22),
                ForgeDsl
                    .Label(ForgeDsl.Path("state.open"))
                    .FontSize(22),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Increment"))
                    .On("tap", ForgeDsl.Increment("count")),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Toggle"))
                    .On("tap", ForgeDsl.Toggle("open")))
            .State("count", 0)
            .State("open", false)
            .Trigger("open", ForgeDsl.Increment("count"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/state/counter");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/state/counter", Handle).WithName("GetStateCounter");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ExampleViews.Value("state.count"),
                ExampleViews.Value("state.open"),
                ExampleViews.Button("Increment").On("tap", ForgeDsl.Increment("count")),
                ExampleViews.Button("Toggle").On("tap", ForgeDsl.Toggle("open")))
            .State("count", 0)
            .State("open", value: false)
            .Trigger("open", ForgeDsl.Increment("count"));
        return ExamplePage.Show(Title, page);
    }
}
