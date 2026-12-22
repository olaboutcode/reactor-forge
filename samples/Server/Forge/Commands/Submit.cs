using ReactorForge.DSL;

namespace Server.Forge.Commands;

/// <summary>
/// Submit sends greeting. The entry id is that key, and the label reads it.
/// </summary>
internal static class Submit
{
    internal const string Title = "Submit";

    internal const string Note = "Submit sends greeting. The entry id is that key, and the label reads it.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .Label(ForgeDsl.Path("state.greeting"))
                    .FontSize(22),
                ForgeDsl
                    .Entry(ForgeDsl.Path("greeting"))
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

    internal const string Data = """
        {
          "greeting": ""
        }
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/commands/submit", Handle).WithName("GetCommandsSubmit");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App, Data),
                ExampleViews.Value("state.greeting"),
                ExampleViews.Field(
                    ForgeDsl
                        .Entry(ForgeDsl.Path("greeting"))
                        .Id("greeting")
                        .Placeholder("Greeting")),
                ExampleViews.Button("Submit").On("submit", ForgeDsl.Submit("greeting", "greeting")))
            .State("greeting", "");
        return ExamplePage.Show(Title, page);
    }
}
