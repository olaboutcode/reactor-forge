using ReactorForge.DSL;

namespace Api.Forge.Commands;

/// <summary>
/// Set writes ready. The label reads state.ready.
/// </summary>
internal static class Set
{
    internal const string Version = "commands-set";

    internal const string Title = "Set";

    internal const string Note = "Set writes ready. The label reads state.ready.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Path("state.ready"))
                    .FontSize(22),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Set ready"))
                    .On("tap", ForgeDsl.Set(
                        "ready",
                        ForgeDsl.Lit("On"))))
            .State("ready", "Off");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/commands/set");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/commands/set", Handle).WithName("GetCommandsSet");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ExampleViews.Value("state.ready"),
                ExampleViews.Button("Set ready").On("tap", ForgeDsl.Set("ready", ForgeDsl.Lit("On"))))
            .State("ready", "Off");
        return ExamplePage.Show(Version, Title, page);
    }
}
