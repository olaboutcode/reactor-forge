using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// Names a color, a size, and a radius. Light and Dark replace the app map and render this document again.
/// </summary>
internal static class Token
{
    internal const string Title = "Token";

    internal const string Note = "Names a color, a size, and a radius. The app map supplies the literals. Light is ink #1C1C1E on card #F7F5F2, body 17, and radius 12. Dark is ink #FFFFFF on card #2C2C2E, body 22, and radius 28. Light and Dark replace the map and render this document again.";

    internal const string Dsl = """
        ForgeDsl.Label(ForgeDsl.Lit("Ink"))
            .TextColor(ForgeDsl.Token("color.ink"))
            .FontSize(ForgeDsl.Token("type.body"))
            .BackgroundColor(ForgeDsl.Token("color.card"))
            .Padding(16);
        ForgeDsl.BoxView()
            .Color(ForgeDsl.Token("color.card"))
            .CornerRadius(ForgeDsl.Token("radius.card"))
            .HeightRequest(72);
        """;

    internal const string App = """
        builder.UseReactorForge(forge => forge.ConfigureTokens(dict =>
        {
            dict["color.ink"] = "#1C1C1E";
            dict["color.card"] = "#F7F5F2";
            dict["type.body"] = "17";
            dict["radius.card"] = "12";
            return dict;
        }));
        """;

    internal static void Map(IEndpointRouteBuilder routes)
        => routes
            .MapGet("/expressions/token", () => ExamplePage.Serve(Title, Note, Dsl, App, Body()))
            .WithName("GetExpressionsToken");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
                ForgeDsl.Label(ForgeDsl.Lit("Ink"))
                    .TextColor(ForgeDsl.Token("color.ink"))
                    .FontSize(ForgeDsl.Token("type.body"))
                    .BackgroundColor(ForgeDsl.Token("color.card"))
                    .Padding(16)
                    .HFill(),
                ForgeDsl.BoxView()
                    .Color(ForgeDsl.Token("color.card"))
                    .CornerRadius(ForgeDsl.Token("radius.card"))
                    .HeightRequest(72)
                    .HFill(),
                ForgeDsl.HStack(
                        ExampleViews.Button("Light").On("tap", ForgeDsl.Popup("light")),
                        ExampleViews.Button("Dark").On("tap", ForgeDsl.Popup("dark")))
                    .Spacing(12))
            .Spacing(16);
    }
}
