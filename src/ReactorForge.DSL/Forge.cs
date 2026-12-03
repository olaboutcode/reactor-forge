namespace ReactorForge.DSL;

/// <summary>
/// Builds the component tree a host returns to a Reactor.Forge client.
/// </summary>
public static class Forge
{
    public static Component Component(string type, params Component[] children)
        => new()
        {
            Type = type,
            Children = children,
        };
}
