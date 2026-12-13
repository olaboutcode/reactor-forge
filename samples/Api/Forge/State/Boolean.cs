using ReactorForge.DSL;

namespace Api.Forge.State;

/// <summary>
/// State stores ready as the boolean false. Set writes Not of that path.
/// </summary>
internal static class Boolean
{
    internal const string Version = "state-boolean";

    internal const string Title = "Boolean";

    internal const string Note = "State stores ready as the boolean false. The label reads the path state.ready. Set writes Not of that path, so the first tap stores true and the next tap stores false.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Path("state.ready"))
                    .FontSize(22),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Flip ready"))
                    .On(
                        "tap",
                        ForgeDsl.Set(
                            "ready",
                            ForgeDsl.Not(ForgeDsl.Path("state.ready")))))
            .State("ready", false);
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/state/boolean");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/state/boolean", Handle).WithName("GetStateBoolean");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ExampleViews.Value("state.ready"),
                ExampleViews.Button("Flip ready").On("tap", ForgeDsl.Set("ready", ForgeDsl.Not(ForgeDsl.Path("state.ready")))))
            .State("ready", false);
        return ExamplePage.Show(Version, Title, page);
    }
}
