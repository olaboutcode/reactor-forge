namespace ReactorForge.DSL;

/// <summary>
/// Builds an object property. <c>ForgeDsl.Object</c> starts one.
/// </summary>
public sealed class FieldMap
{
    private readonly Dictionary<string, PropertyValue> _values = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Sets a text field.
    /// </summary>
    public FieldMap Set(string name, string literal)
    {
        ArgumentNullException.ThrowIfNull(literal);
        return Assign(name, new Literal(new Text(literal)));
    }

    /// <summary>
    /// Sets a number field.
    /// </summary>
    public FieldMap Set(string name, double number) => Assign(name, new Literal(new Number(number)));

    /// <summary>
    /// Sets a boolean field.
    /// </summary>
    public FieldMap Set(string name, bool flag) => Assign(name, new Literal(new Flag(flag)));

    /// <summary>
    /// Sets a field from an expression.
    /// </summary>
    public FieldMap Set(string name, Expr expression) => Assign(name, expression);

    /// <summary>
    /// Sets a field from another object.
    /// </summary>
    public FieldMap Set(string name, FieldMap fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return Assign(name, fields.ToFields());
    }

    internal Fields ToFields() => new(new Dictionary<string, PropertyValue>(_values, StringComparer.Ordinal));

    private FieldMap Assign(string name, PropertyValue value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        _values[name] = value;
        return this;
    }
}
