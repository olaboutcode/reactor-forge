using ReactorForge.DSL;

namespace Server.Forge.Commands;

/// <summary>
/// Intent names a call. Share reads url. Copy has no value. The host is told, and this build does not perform the call.
/// </summary>
internal static class Intent
{
    internal const string Title = "Intent";

    internal const string Note = "Intent names a call. Share reads url. Copy has no value. The host is told, and this build does not perform the call.";

    internal const string Dsl = """
        ForgeDsl.Label(ForgeDsl.Path("url"));

        ForgeDsl
            .Button(ForgeDsl.Lit("Share"))
            .On("tap", ForgeDsl.Intent("share", ForgeDsl.Path("url")));

        ForgeDsl
            .Button(ForgeDsl.Lit("Copy"))
            .On("tap", ForgeDsl.Intent("copy"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/commands/intent")
            .Data(data)
            .OnIntent(intent =>
            {
                if (intent is NamedIntent named)
                {
                    var name = named.Name;
                    var value = named.Value;
                }
            });
        """;

    internal const string Data = """
        {
          "url": "https://example.com/one"
        }
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/commands/intent", () => ExamplePage.Serve(Title, Note, Dsl, App, Data, Body())).WithName("GetCommandsIntent");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
                ExampleViews.Value("url"),
                ExampleViews.Button("Share").On("tap", ForgeDsl.Intent("share", ForgeDsl.Path("url"))),
                ExampleViews.Button("Copy").On("tap", ForgeDsl.Intent("copy")))
            .Spacing(12);
    }
}
