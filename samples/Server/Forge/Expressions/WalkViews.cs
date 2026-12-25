using ReactorForge.DSL;

namespace Server.Forge.Expressions;

/// <summary>
/// One walk whose predicate is and, or, or not. lines draws the titles. count, min, and max read that same predicate.
/// </summary>
internal static class WalkViews
{
    internal static ComponentNode Group(string caption, Expr predicate)
    {
        var rows = ForgeDsl.Filter(ForgeDsl.Path("rows"), predicate);
        var scores = ForgeDsl.Map(rows, ForgeDsl.Path("score"));
        return ForgeDsl
            .VStack(
                ForgeDsl.Label(ForgeDsl.Lit(caption)).FontSize(13).TextColor(ExampleViews.Muted),
                ForgeDsl.Component("lines").Value(rows),
                ExpressionView.Line("count", ForgeDsl.Count(ForgeDsl.Path("rows"), predicate)),
                ExpressionView.Line("min score", ForgeDsl.Min(scores)),
                ExpressionView.Line("max score", ForgeDsl.Max(scores)))
            .Spacing(8);
    }
}
