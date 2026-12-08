using ReactorForge.DSL;

namespace Api.Forge;

/// <summary>
/// Returns the expression document.
/// Each block is one opcode. The sentence names each side, and the lines under it are those values.
/// </summary>
public static class GetExpressionsEndpoint
{
    private const string Ink = "#1C1C1E";

    private const string Muted = "#8E8E93";

    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        routes.MapGet("/expressions", Handle).WithName("GetExpressions");
    }

    private static IResult Handle() => Results.Ok(GetForgeResponse.From(ExpressionsDocument()));

    private static ForgeDocument ExpressionsDocument()
    {
        return ForgeDsl
            .Document("expressions")
            .Page(
                "show",
                Page(),
                "Expressions");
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
            Note("Each block is one opcode. The sentence names the path or literal. The lines under it are those values. The large text is the result."),
            Eq(),
            Ne(),
            Lt(),
            Gt(),
            And(),
            Or(),
            Not(),
            Add(),
            Sub(),
            Mul(),
            Div(),
            Concat(),
            If(),
            Coalesce());
    }

    private static ComponentNode Eq()
    {
        return Example(
            "Eq",
            "Compares the path title with the literal One. The data document sets title to the text One, so both sides are One.",
            ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("One")),
            ("path title", ForgeDsl.Path("title")),
            ("literal One", ForgeDsl.Lit("One")));
    }

    private static ComponentNode Ne()
    {
        return Example(
            "Ne",
            "Compares the path title with the path other. title is the text One. other is the text Two.",
            ForgeDsl.Ne(ForgeDsl.Path("title"), ForgeDsl.Path("other")),
            ("path title", ForgeDsl.Path("title")),
            ("path other", ForgeDsl.Path("other")));
    }

    private static ComponentNode Lt()
    {
        return Example(
            "Lt",
            "Compares the path count with the path limit. count is the number 4. limit is the number 10.",
            ForgeDsl.Lt(ForgeDsl.Path("count"), ForgeDsl.Path("limit")),
            ("path count", ForgeDsl.Path("count")),
            ("path limit", ForgeDsl.Path("limit")));
    }

    private static ComponentNode Gt()
    {
        return Example(
            "Gt",
            "Compares the path count with the literal 2. count is the number 4.",
            ForgeDsl.Gt(ForgeDsl.Path("count"), ForgeDsl.Lit(2)),
            ("path count", ForgeDsl.Path("count")),
            ("literal 2", ForgeDsl.Lit(2)));
    }

    private static ComponentNode And()
    {
        return Example(
            "And",
            "True only when both sides are true. The path ready is the boolean true. The other side compares the path title with the literal One. title is the text One.",
            ForgeDsl.And(ForgeDsl.Path("ready"), ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("One"))),
            ("path ready", ForgeDsl.Path("ready")),
            ("Eq of path title and literal One", ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("One"))));
    }

    private static ComponentNode Or()
    {
        return Example(
            "Or",
            "True when either side is true. The path ready is the boolean true. The other side compares the path title with the literal Two. title is the text One, so that comparison is false.",
            ForgeDsl.Or(ForgeDsl.Path("ready"), ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("Two"))),
            ("path ready", ForgeDsl.Path("ready")),
            ("Eq of path title and literal Two", ForgeDsl.Eq(ForgeDsl.Path("title"), ForgeDsl.Lit("Two"))));
    }

    private static ComponentNode Not()
    {
        return Example(
            "Not",
            "Flips the path ready. ready is the boolean true.",
            ForgeDsl.Not(ForgeDsl.Path("ready")),
            ("path ready", ForgeDsl.Path("ready")));
    }

    private static ComponentNode Add()
    {
        return Example(
            "Add",
            "Adds the literal 1 to the path count. count is the number 4.",
            ForgeDsl.Add(ForgeDsl.Path("count"), ForgeDsl.Lit(1)),
            ("path count", ForgeDsl.Path("count")),
            ("literal 1", ForgeDsl.Lit(1)));
    }

    private static ComponentNode Sub()
    {
        return Example(
            "Sub",
            "Subtracts the path count from the path limit. limit is the number 10. count is the number 4.",
            ForgeDsl.Sub(ForgeDsl.Path("limit"), ForgeDsl.Path("count")),
            ("path limit", ForgeDsl.Path("limit")),
            ("path count", ForgeDsl.Path("count")));
    }

    private static ComponentNode Mul()
    {
        return Example(
            "Mul",
            "Multiplies the path count by the literal 2. count is the number 4.",
            ForgeDsl.Mul(ForgeDsl.Path("count"), ForgeDsl.Lit(2)),
            ("path count", ForgeDsl.Path("count")),
            ("literal 2", ForgeDsl.Lit(2)));
    }

    private static ComponentNode Div()
    {
        return Example(
            "Div",
            "Divides the path limit by the path count. limit is the number 10. count is the number 4.",
            ForgeDsl.Div(ForgeDsl.Path("limit"), ForgeDsl.Path("count")),
            ("path limit", ForgeDsl.Path("limit")),
            ("path count", ForgeDsl.Path("count")));
    }

    private static ComponentNode Concat()
    {
        return Example(
            "Concat",
            "Joins the path left, a literal space, and the path right. left is the text Good. right is the text morning. The space line looks empty.",
            ForgeDsl.Concat(
                ForgeDsl.Path("left"),
                ForgeDsl.Lit(" "),
                ForgeDsl.Path("right")),
            ("path left", ForgeDsl.Path("left")),
            ("literal space", ForgeDsl.Lit(" ")),
            ("path right", ForgeDsl.Path("right")));
    }

    private static ComponentNode If()
    {
        return Example(
            "If",
            "Reads the path ready and returns one of two literals. ready is the boolean true, so the result is the literal Yes. The other literal is No.",
            ForgeDsl.If(
                ForgeDsl.Path("ready"),
                ForgeDsl.Lit("Yes"),
                ForgeDsl.Lit("No")),
            ("path ready", ForgeDsl.Path("ready")),
            ("literal Yes", ForgeDsl.Lit("Yes")),
            ("literal No", ForgeDsl.Lit("No")));
    }

    private static ComponentNode Coalesce()
    {
        return Example(
            "Coalesce",
            "Reads the path note and uses the literal Fallback when that path is missing. note is not in the data document, so its line is empty.",
            ForgeDsl.Coalesce(ForgeDsl.Path("note"), ForgeDsl.Lit("Fallback")),
            ("path note", ForgeDsl.Path("note")),
            ("literal Fallback", ForgeDsl.Lit("Fallback")));
    }

    private static ComponentNode Example(string name, string detail, Expr result, params (string Caption, Expr Value)[] sides)
    {
        var children = new ComponentNode[sides.Length + 3];
        children[0] = Heading(name);
        children[1] = Note(detail);
        for (var index = 0; index < sides.Length; index++)
        {
            children[index + 2] = Side(sides[index].Caption, sides[index].Value);
        }

        children[^1] = Result(result);
        return ForgeDsl
            .VStack(children)
            .Spacing(4);
    }

    private static ComponentNode Stack(params ComponentNode[] children)
    {
        return ForgeDsl
            .VStack(children)
            .Spacing(16)
            .Padding(24)
            .VStart();
    }

    private static ComponentNode Side(string caption, Expr value)
    {
        return ForgeDsl
            .VStack(
                Caption(caption),
                Operand(value))
            .Spacing(2);
    }

    private static ComponentNode Heading(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(16)
            .TextColor(Ink);
    }

    private static ComponentNode Caption(string text)
    {
        return ForgeDsl
            .Label(ForgeDsl.Lit(text))
            .FontSize(13)
            .TextColor(Muted);
    }

    private static ComponentNode Operand(Expr value)
    {
        return ForgeDsl
            .Label(value)
            .FontSize(16)
            .TextColor(Ink);
    }

    private static ComponentNode Result(Expr value)
    {
        return ForgeDsl
            .Label(value)
            .FontSize(22)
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
