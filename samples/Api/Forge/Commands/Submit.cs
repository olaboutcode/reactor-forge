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

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Path("state.greeting"))
                    .FontSize(22),
                ForgeDsl
                    .Entry("greeting")
                    .Id("greeting")
                    .Placeholder("Greeting"),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Submit"))
                    .On("submit", ForgeDsl.Submit("greeting", "greeting")))
            .State("greeting", "");
        """;

    internal const string App = """
        Forge.Submit(Submitted);

        new ForgeView()
            .Url("http://localhost:5257/commands/submit")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/commands/submit", Handle).WithName("GetCommandsSubmit");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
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
