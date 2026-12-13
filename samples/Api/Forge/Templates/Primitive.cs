using ReactorForge.DSL;

namespace Api.Forge.Templates;

/// <summary>
/// A template named label is stored and not used, because label is a registered primitive.
/// </summary>
internal static class Primitive
{
    internal const string Version = "templates-primitive";

    internal const string Title = "Primitive";

    internal const string Note = "Define also stores a template named label. Its text would be This template is named label and is not used. label is a registered primitive, so that template is not expanded. The label below reads the path title on the page. That path is the text One.";

    internal const string Dsl = """
        ForgeDsl
            .Document("templates-primitive")
            .Define(
                "label",
                ForgeDsl
                    .Label(ForgeDsl.Lit(
                        "This template is named label and is not used."))
                    .FontSize(22))
            .Page(
                "show",
                ForgeDsl
                    .Label("title")
                    .FontSize(22),
                "Primitive");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/templates/primitive")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/templates/primitive", Handle).WithName("GetTemplatesPrimitive");

    private static IResult Handle()
    {
        return ExamplePage.Ok(
            ForgeDsl
                .Document(Version)
                .Define("label", Ignored())
                .Page(
                    "show",
                    ExampleViews.Stack(
                        ExampleViews.Note(Note),
                        ExampleViews.Code(Dsl, App),
                        ForgeDsl.Label("title").FontSize(22).TextColor(ExampleViews.Ink)),
                    Title));
    }

    private static ComponentNode Ignored()
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit("This template is named label and is not used."))
            .FontSize(22)
            .TextColor(ExampleViews.Ink);
    }
}
