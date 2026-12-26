using ReactorForge.DSL;

namespace Server.Forge.When;

/// <summary>
/// State switches on state.mode. The page starts at one.
/// </summary>
internal static class PageSwitch
{
    internal const string Title = "Page switch";

    internal const string Note = "State switches on state.mode. The page starts at one, so the first case shows One. The One and Two buttons write those values. Other writes other, and the default shows Other.";

    internal const string Dsl = """
        ForgeDsl
            .VStack(
                ForgeDsl
                    .State("state.mode")
                    .Case("one", ForgeDsl.Label(ForgeDsl.Lit("One")).FontSize(22))
                    .Case("two", ForgeDsl.Label(ForgeDsl.Lit("Two")).FontSize(22))
                    .Default(ForgeDsl.Label(ForgeDsl.Lit("Other")).FontSize(22)),
                ForgeDsl
                    .Button(ForgeDsl.Lit("One"))
                    .On(
                        "tap",
                        ForgeDsl.Set(
                            "mode",
                            ForgeDsl.Lit("one"))),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Two"))
                    .On(
                        "tap",
                        ForgeDsl.Set(
                            "mode",
                            ForgeDsl.Lit("two"))),
                ForgeDsl
                    .Button(ForgeDsl.Lit("Other"))
                    .On(
                        "tap",
                        ForgeDsl.Set(
                            "mode",
                            ForgeDsl.Lit("other"))))
            .State("mode", "one");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/when/page-switch");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/when/page-switch", Handle).WithName("GetWhenPageSwitch");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ForgeDsl
                    .State("state.mode")
                    .Case("one", ExampleViews.Literal("One"))
                    .Case("two", ExampleViews.Literal("Two"))
                    .Default(ExampleViews.Literal("Other")),
                ExampleViews.Button("One").On("tap", ForgeDsl.Set("mode", ForgeDsl.Lit("one"))),
                ExampleViews.Button("Two").On("tap", ForgeDsl.Set("mode", ForgeDsl.Lit("two"))),
                ExampleViews.Button("Other").On("tap", ForgeDsl.Set("mode", ForgeDsl.Lit("other"))))
            .State("mode", "one");
        return ExamplePage.Show(Title, page);
    }
}
