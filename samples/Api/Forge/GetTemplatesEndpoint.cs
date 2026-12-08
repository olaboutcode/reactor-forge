using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the template document.
/// Define stores line and row. Use places row once for each item.
/// A template named label is stored and not used, because label is a registered primitive.
/// </summary>
public static class GetTemplatesEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/templates", Handle).WithName("GetTemplates");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(TemplatesDocument()));

    private static ForgeDocument TemplatesDocument()
    {
        return ForgeDsl
            .Document("templates")
            .Define("line", Line())
            .Define("row", Row())
            .Define("label", Ignored())
            .Page(
                "show",
                Page(),
                "Templates");
    }

    private static ComponentNode Page()
    {
        return ForgeDsl
            .ScrollView(Body())
            .VFill();
    }

    private static ComponentNode Body()
    {
        return Stack(
            Heading("Define and Use"),
            Note("Define stores line and row. line is a label of the path title. row is a vStack of Use(line) and a label of the path note. The vStack below sets items to rows, and its only child is Use(row). Inside a row, title and note come from that row. Alpha's note is From the row template. Beta's note is Same template."),
            Rows(),
            Heading("A registered name stays a primitive"),
            Note("Define also stores a template named label. Its text would be This template is named label and is not used. label is a registered primitive, so that template is not expanded. The label below reads the path title on the page. That path is the text One."),
            PageTitle());
    }

    private static ComponentNode Line()
    {
        return ForgeDsl
            .Label("title")
            .FontSize(22)
            .TextColor(Ink);
    }

    private static ComponentNode Row()
    {
        return ForgeDsl
            .VStack(
                ForgeDsl.Use("line"),
                Detail())
            .Spacing(4);
    }

    private static ComponentNode Ignored()
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit("This template is named label and is not used."))
            .FontSize(22)
            .TextColor(Ink);
    }

    private static ComponentNode Rows()
    {
        return ForgeDsl
            .VStack(ForgeDsl.Use("row"))
            .Items("rows")
            .Spacing(16);
    }

    private static ComponentNode PageTitle()
    {
        return ForgeDsl
            .Label("title")
            .FontSize(22)
            .TextColor(Ink);
    }

    private static ComponentNode Detail()
    {
        return ForgeDsl
            .Label("note")
            .FontSize(16)
            .TextColor(Muted);
    }

    private static ComponentNode Stack(params ComponentNode[] children)
    {
        return ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .VStart();
    }

    private static ComponentNode Heading(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Ink);
    }

    private static ComponentNode Note(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Muted);
    }
}
