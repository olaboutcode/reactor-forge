using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// The sides of one opcode and the large result under them.
/// </summary>
internal static class ExpressionView
{
    internal static ComponentNode Show(Expr result, params (string Caption, Expr Value)[] sides)
    {
        var children = new ComponentNode[sides.Length + 1];
        for (var index = 0; index < sides.Length; index++)
        {
            children[index] = Side(sides[index].Caption, sides[index].Value);
        }

        children[^1] = Result(result);
        return ForgeDsl.VStack(children).Spacing(4);
    }

    private static ComponentNode Side(string caption, Expr value)
    {
        return ForgeDsl
            .VStack(
                ForgeDsl.Label(ForgeDsl.Lit(caption)).FontSize(13).TextColor(ExampleViews.Muted),
                ForgeDsl.Label(value).FontSize(16).TextColor(ExampleViews.Ink))
            .Spacing(2);
    }

    internal static ComponentNode Line(string caption, Expr value)
    {
        return ForgeDsl
            .VStack(
                ForgeDsl.Label(ForgeDsl.Lit(caption)).FontSize(13).TextColor(ExampleViews.Muted),
                ForgeDsl.Label(value).FontSize(22).TextColor(ExampleViews.Ink))
            .Spacing(2);
    }

    /// <summary>
    /// A collection that walks an expression and draws each row title.
    /// </summary>
    internal static ComponentNode Titles(Expr items)
    {
        return ForgeDsl
            .CollectionView(items, ForgeDsl.Label(ForgeDsl.Path("title")).FontSize(22).TextColor(ExampleViews.Ink))
            .HeightRequest(120);
    }

    private static ComponentNode Result(Expr value) => ForgeDsl.Label(value).FontSize(22).TextColor(ExampleViews.Ink);
}
