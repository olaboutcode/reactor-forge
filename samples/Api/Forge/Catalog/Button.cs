using ReactorForge.DSL;

namespace Api.Forge.Catalog;

/// <summary>
/// ImageSource is phosphor_plus_circle. The text is Add. ContentLayout puts the image on the left with spacing 8. A tap writes Clicked. The label reads state.pressed.
/// </summary>
internal static class Button
{
    internal const string Version = "catalog-button";

    internal const string Title = "Button";

    internal const string Note = "ImageSource is phosphor_plus_circle. The text is Add. ContentLayout puts the image on the left with spacing 8. A tap writes Clicked. The label reads state.pressed.";

    internal const string Dsl = """
        ForgeDsl
            .HStack(
                ForgeDsl
                    .Button(ForgeDsl.Lit("Add"))
                    .ImageSource("phosphor_plus_circle")
                    .ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Left, 8))
                    .TextColor("#FFFFFF")
                    .BackgroundColor("#512BD4")
                    .HeightRequest(44)
                    .CornerRadius(12)
                    .HStart()
                    .VCenter()
                    .On("tap", ForgeDsl.Set("pressed", ForgeDsl.Lit("Clicked"))),
                ForgeDsl
                    .Label(ForgeDsl.Path("state.pressed"))
                    .FontSize(22)
                    .VCenter())
            .Spacing(12)
            .State("pressed", "Waiting");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/catalog/button");
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/catalog/button", Page).WithName("GetCatalogButton");

    private static IResult Page()
    {
        var page = ExampleViews
            .Stack(
                ExampleViews.Note(Note),
                ExampleViews.Code(Dsl, App),
                ForgeDsl.HStack(
                    Control(),
                    ExampleViews.Value("state.pressed").VCenter()
                )
                .Spacing(12)
            )
            .State("pressed", "Waiting");
        return ExamplePage.Show(Version, Title, page);
    }

    private static ComponentNode Control()
    {
        return ForgeDsl
            .Button(ForgeDsl.Lit("Add"))
            .ImageSource("phosphor_plus_circle")
            .ContentLayout(new ButtonContentLayout(ButtonContentLayout.ImagePosition.Left, 8))
            .TextColor(ExampleViews.White)
            .BackgroundColor(ExampleViews.Primary)
            .HeightRequest(44)
            .CornerRadius(12)
            .HStart()
            .VCenter()
            .On("tap", ForgeDsl.Set("pressed", ForgeDsl.Lit("Clicked")));
    }
}
