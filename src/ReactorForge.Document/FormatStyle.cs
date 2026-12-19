namespace ReactorForge.Document;

/// <summary>
/// How <see cref="Format"/> renders a value. The document stores the lowercase name.
/// </summary>
public enum FormatStyle
{
    /// <summary>
    /// A short date.
    /// </summary>
    Date,

    /// <summary>
    /// A short time.
    /// </summary>
    Time,

    /// <summary>
    /// A number.
    /// </summary>
    Number,

    /// <summary>
    /// A currency amount. The next argument is an ISO code.
    /// </summary>
    Currency,

    /// <summary>
    /// A percent. 1 is 100%.
    /// </summary>
    Percent,

    /// <summary>
    /// A singular or plural word. The next arguments are the singular and the plural.
    /// </summary>
    Count,
}
