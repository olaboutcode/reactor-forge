using ReactorForge.DSL;

namespace Api.Forge.Properties;

/// <summary>
/// IsVisible on the last label is the path state.shown. Set writes Not of that path.
/// </summary>
internal static class IsVisible
{
    internal const string Version = "properties-is-visible";

    internal const string Title = "Is visible";

    internal const string Note = "IsVisible on the last label is the path state.shown. State stores shown as the boolean true. Set writes Not of that path. The first tap stores false and hides the label. The next tap stores true and shows it again.";

    internal const string Dsl = """
        ForgeDsl
            .Label(ForgeDsl.Lit("Visible while state.shown is true."))
            .FontSize(22)
            .IsVisible(ForgeDsl.Path("state.shown"));

        ForgeDsl
            .Button(ForgeDsl.Lit("Flip shown"))
            .On(
                "tap",
                ForgeDsl.Set(
                    "shown",
                    ForgeDsl.Not(ForgeDsl.Path("state.shown"))));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/is-visible")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/properties/is-visible", Handle).WithName("GetPropertiesIsVisible");

    private static IResult Handle()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ExampleViews.Value("state.shown"),
                ExampleViews.Button("Flip shown").On("tap", ForgeDsl.Set("shown", ForgeDsl.Not(ForgeDsl.Path("state.shown")))),
                ForgeDsl
                    .Label(ForgeDsl.Lit("Visible while state.shown is true."))
                    .FontSize(22)
                    .TextColor(ExampleViews.Ink)
                    .IsVisible(ForgeDsl.Path("state.shown")))
            .State("shown", true);
        return ExamplePage.Show(Version, Title, page);
    }
}
