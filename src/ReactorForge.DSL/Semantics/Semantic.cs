using ReactorForge.DSL.Internals;

namespace ReactorForge.DSL.Semantics;

/// <summary>
/// Sets the screen-reader properties MAUI defines and MauiReactor does not wrap.
/// </summary>
public static class Semantic
{
    /// <summary>
    /// Sets the screen-reader description.
    /// </summary>
    public static ComponentNode SemanticDescription(this ComponentNode component, string value)
        => component.Property("semanticDescription", value);

    /// <summary>
    /// Sets the screen-reader description from an expression.
    /// </summary>
    public static ComponentNode SemanticDescription(this ComponentNode component, Expr value)
        => component.Property("semanticDescription", value);

    /// <summary>
    /// Sets the screen-reader heading level.
    /// </summary>
    public static ComponentNode Heading(this ComponentNode component, HeadingLevel level)
        => component.Property("headingLevel", HeadingNames.Name(level));
}
