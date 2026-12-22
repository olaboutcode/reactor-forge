using ReactorForge.DSL;

namespace Server.Forge.State;

/// <summary>
/// State stores copied as the text Empty. Set writes the path source into copied.
/// </summary>
internal static class Path
{
    internal const string Title = "Path";

    internal const string Note = "State stores copied as the text Empty. The data document sets source to the text Copied. Set writes the path source into copied. The label reads the path state.copied.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Path("state.copied"))
                    .FontSize(22),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Copy source"))
                    .On(
                        "tap",
                        ForgeDsl.Set(
                            "copied",
                            ForgeDsl.Path("source"))))
            .State("copied", "Empty");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/state/path")
            .Data(data);
        """;

    internal const string Data = """
        {
          "source": "Copied"
        }
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/state/path", Handle).WithName("GetStatePath");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App, Data),
                ExampleViews.Value("state.copied"),
                ExampleViews.Button("Copy source").On("tap", ForgeDsl.Set("copied", ForgeDsl.Path("source"))))
            .State("copied", "Empty");
        return ExamplePage.Show(Title, page);
    }
}
