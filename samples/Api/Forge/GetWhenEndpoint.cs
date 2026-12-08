using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the when document.
/// A false when hides that node and its children.
/// On a node with items, the first true when builds the row, and a child with no when matches the rest.
/// </summary>
public static class GetWhenEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/when", Handle).WithName("GetWhen");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(WhenDocument()));

    private static ForgeDocument WhenDocument()
    {
        return ForgeDsl
            .Document("when")
            .Page(
                "show",
                Page(),
                "When");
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
            Heading("Hide a node"),
            Note("A when that is false hides that node and its children. The path kind is the text article."),
            Note("This label compares the path kind with the literal article. kind is article, so the when is true."),
            Shown(),
            Note("The next label compares the path kind with the literal audio. kind is article, so that when is false and the label is not rendered."),
            Hidden(),
            Note("This stack compares the path kind with the literal audio. kind is article, so the stack is hidden. The child has no when, and it is hidden with the stack."),
            HiddenStack(),
            Heading("Prototypes"),
            Note("This vStack sets items to rows, so its children are prototypes. The first when that is true builds the row. A child with no when matches the rows that remain. One is kind article and uses the first child. Two is kind audio and uses the second. Three is kind other, so it uses the child with no when."),
            MatchedRows(),
            Heading("Omit a row"),
            Note("Every child below has a when. One matches the literal article. Two matches the literal audio. Three is kind other, so it matches neither when and that row is omitted."),
            OmittedRows());
    }

    private static ComponentNode Shown()
    {
        return Value("Shown")
            .When(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")));
    }

    private static ComponentNode Hidden()
    {
        return Value("Hidden")
            .When(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio")));
    }

    private static ComponentNode HiddenStack()
    {
        return ForgeDsl
            .VStack(Value("Child of a hidden stack"))
            .When(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio")));
    }

    private static ComponentNode MatchedRows()
    {
        return ForgeDsl
            .VStack(
                ArticleRow("First when. "),
                AudioRow("Second when. "),
                Row("No when. "))
            .Items("rows")
            .Spacing(8);
    }

    private static ComponentNode OmittedRows()
    {
        return ForgeDsl
            .VStack(
                ArticleRow("Article when. "),
                AudioRow("Audio when. "))
            .Items("rows")
            .Spacing(8);
    }

    private static ComponentNode ArticleRow(string prefix)
    {
        return Row(prefix)
            .When(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("article")));
    }

    private static ComponentNode AudioRow(string prefix)
    {
        return Row(prefix)
            .When(ForgeDsl.Eq(ForgeDsl.Path("kind"), ForgeDsl.Lit("audio")));
    }

    private static ComponentNode Row(string prefix)
    {
        return ForgeDsl
            .Label(ForgeDsl.Concat(
                ForgeDsl.Lit(prefix + "kind is "),
                ForgeDsl.Path("kind"),
                ForgeDsl.Lit(". title is "),
                ForgeDsl.Path("title")))
            .FontSize(22)
            .TextColor(Ink);
    }

    private static ComponentNode Value(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(22)
            .TextColor(Ink);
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
