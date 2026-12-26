namespace Server.Forge;

/// <summary>
/// Maps one expression document per opcode.
/// </summary>
public static class GetExpressionsEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        Expressions.Eq.Map(routes);
        Expressions.Ne.Map(routes);
        Expressions.Lt.Map(routes);
        Expressions.Gt.Map(routes);
        Expressions.And.Map(routes);
        Expressions.Or.Map(routes);
        Expressions.Not.Map(routes);
        Expressions.Add.Map(routes);
        Expressions.Sub.Map(routes);
        Expressions.Mul.Map(routes);
        Expressions.Div.Map(routes);
        Expressions.Bounds.Map(routes);
        Expressions.Concat.Map(routes);
        Expressions.Contains.Map(routes);
        Expressions.StartsWith.Map(routes);
        Expressions.EndsWith.Map(routes);
        Expressions.Text.Map(routes);
        Expressions.Match.Map(routes);
        Expressions.Search.Map(routes);
        Expressions.If.Map(routes);
        Expressions.Coalesce.Map(routes);
        Expressions.Format.Map(routes);
        Expressions.Token.Map(routes);
        Expressions.Filter.Map(routes);
        Expressions.Map.Route(routes);
        Expressions.Count.Map(routes);
        Expressions.Sum.Map(routes);
        Expressions.Min.Map(routes);
        Expressions.Max.Map(routes);
        Expressions.Slice.Map(routes);
        Expressions.FilterAnd.Map(routes);
        Expressions.FilterOr.Map(routes);
        Expressions.FilterNot.Map(routes);
    }
}
