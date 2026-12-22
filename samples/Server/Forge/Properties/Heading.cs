using ReactorForge.DSL;
using ReactorForge.DSL.Semantics;

namespace Server.Forge.Properties;

/// <summary>
/// Prayers is a level 1 heading. Close is a button. Its screen-reader description is the path hint. The data document sets hint to Closes this page.
/// </summary>
internal static class Heading
{
    internal const string Title = "Heading";

    internal const string Note = "Prayers is a level 1 heading. Close is a button. Its screen-reader description is the path hint. The data document sets hint to Closes this page.";

    internal const string Dsl = """
        using ReactorForge.DSL.Semantics;

        ForgeDsl
            .Label(ForgeDsl.Lit("Prayers"))
            .Heading(HeadingLevel.Level1);

        ForgeDsl
            .Button(ForgeDsl.Lit("Close"))
            .SemanticDescription(ForgeDsl.Path("hint"));
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/properties/heading")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes)
        => routes.MapGet(
                "/properties/heading",
                () => ExamplePage.Serve(Title, Note, Dsl, App, PropertyData.Hint, Body())
            ).WithName("GetPropertiesHeading");

    private static ComponentNode Body()
    {
        return ForgeDsl.VStack(
            ForgeDsl
                .Label(ForgeDsl.Lit("Prayers"))
                .Heading(HeadingLevel.Level1)
                .FontSize(28)
                .TextColor(ExampleViews.Ink),
            ExampleViews.Value("hint"),
            ExampleViews.Button("Close").SemanticDescription(ForgeDsl.Path("hint")))
        .Spacing(16);
    }
}
