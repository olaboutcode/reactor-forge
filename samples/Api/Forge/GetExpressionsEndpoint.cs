namespace Api.Forge;

/// <summary>
/// Maps one expression document per opcode.
/// </summary>
public static class GetExpressionsEndpoint
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        global::Api.Forge.Expressions.Eq.Map(routes);
        global::Api.Forge.Expressions.Ne.Map(routes);
        global::Api.Forge.Expressions.Lt.Map(routes);
        global::Api.Forge.Expressions.Gt.Map(routes);
        global::Api.Forge.Expressions.And.Map(routes);
        global::Api.Forge.Expressions.Or.Map(routes);
        global::Api.Forge.Expressions.Not.Map(routes);
        global::Api.Forge.Expressions.Add.Map(routes);
        global::Api.Forge.Expressions.Sub.Map(routes);
        global::Api.Forge.Expressions.Mul.Map(routes);
        global::Api.Forge.Expressions.Div.Map(routes);
        global::Api.Forge.Expressions.Concat.Map(routes);
        global::Api.Forge.Expressions.If.Map(routes);
        global::Api.Forge.Expressions.Coalesce.Map(routes);
    }
}
