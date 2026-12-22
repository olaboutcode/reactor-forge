using ReactorForge.DSL;

namespace Server.Forge.Templates;

/// <summary>
/// Define stores line and row. Use places row once for each item.
/// </summary>
internal static class Rows
{
    internal const string Title = "Rows";

    internal const string Note = "Define stores line and row. line is a label of the path title. row is a vStack of Use(line) and a label of the path note. The vStack below sets items to rows, and its only child is Use(row). Inside a row, title and note come from that row. Alpha's note is From the row template. Beta's note is Same template.";

    internal const string Dsl = """
        ForgeDsl
            .Document()
            .Define(
                "line",
                ForgeDsl
                    .Label(ForgeDsl.Path("title"))
                    .FontSize(22))
            .Define(
                "row",
                ForgeDsl
                    .VStack(
                        ForgeDsl.Use("line"),
                        ForgeDsl
                            .Label(ForgeDsl.Path("note"))
                            .FontSize(16))
                    .Spacing(4))
            .Page(
                "show",
                ForgeDsl
                    .VStack(ForgeDsl.Use("row"))
                    .Items(ForgeDsl.Path("rows"))
                    .Spacing(16),
                "Rows");
        """;

    internal const string App = """
        new ForgeView()
            .Url("http://localhost:5257/templates/rows")
            .Data(data);
        """;

    internal static void Map(IEndpointRouteBuilder routes) => routes.MapGet("/templates/rows", Handle).WithName("GetTemplatesRows");

    private static IResult Handle()
    {
        return ExamplePage.Ok(
            ForgeDsl
                .Document()
                .Define("line", Line())
                .Define("row", Row())
                .Page(
                    "show",
                    ExampleViews.Stack(
                        ExampleViews.Note(Note),
                        ExampleViews.Code(Dsl, App, TemplateData.Document),
                        Uses()),
                    Title));
    }

    private static ComponentNode Line() => ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22).TextColor(ExampleViews.Ink);

    private static ComponentNode Row()
    {
        return ForgeDsl
            .VStack(
                ForgeDsl.Use("line"),
                ForgeDsl.Label(ForgeDsl.Path("note")).FontSize(16).TextColor(ExampleViews.Muted))
            .Spacing(4);
    }

    private static ComponentNode Uses() => ForgeDsl.VStack(ForgeDsl.Use("row")).Items(ForgeDsl.Path("rows")).Spacing(16);
}
