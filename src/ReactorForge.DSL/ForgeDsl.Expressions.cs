namespace ReactorForge.DSL;

/// <summary>
/// Expression factories. <see cref="Path"/> reads the data document. <see cref="Lit(string)"/> writes a literal.
/// </summary>
public static partial class ForgeDsl
{
    /// <summary>
    /// Reads <paramref name="path"/> from the data document. Inside a row, the row is the scope.
    /// </summary>
    public static Path Path(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return new Path(path);
    }

    public static Expr Lit(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return new Literal(new Text(text));
    }

    public static Expr Lit(double number) => new Literal(new Number(number));

    public static Expr Lit(bool flag) => new Literal(new Flag(flag));

    public static Expr Eq(Expr left, Expr right) => new Eq(left, right);

    public static Expr Ne(Expr left, Expr right) => new Ne(left, right);

    public static Expr Lt(Expr left, Expr right) => new Lt(left, right);

    public static Expr Gt(Expr left, Expr right) => new Gt(left, right);

    /// <summary>
    /// True when <paramref name="text"/> contains <paramref name="part"/>. The check is ordinal.
    /// </summary>
    public static Expr Contains(Expr text, Expr part) => new Contains(text, part);

    /// <summary>
    /// True when <paramref name="text"/> starts with <paramref name="prefix"/>. The check is ordinal.
    /// </summary>
    public static Expr StartsWith(Expr text, Expr prefix) => new StartsWith(text, prefix);

    /// <summary>
    /// True when <paramref name="text"/> ends with <paramref name="suffix"/>. The check is ordinal.
    /// </summary>
    public static Expr EndsWith(Expr text, Expr suffix) => new EndsWith(text, suffix);

    /// <summary>
    /// Lowercase text. The mapping uses the invariant culture.
    /// </summary>
    public static Expr ToLower(Expr text) => new ToLower(text);

    /// <summary>
    /// Uppercase text. The mapping uses the invariant culture.
    /// </summary>
    public static Expr ToUpper(Expr text) => new ToUpper(text);

    /// <summary>
    /// Removes whitespace from both ends.
    /// </summary>
    public static Expr Trim(Expr text) => new Trim(text);

    /// <summary>
    /// The rest of <paramref name="text"/> from <paramref name="start"/>. The start is a whole number from 0.
    /// </summary>
    public static Expr Substring(Expr text, Expr start) => new Substring(text, start, null);

    /// <summary>
    /// <paramref name="length"/> characters of <paramref name="text"/> from <paramref name="start"/>. Both are whole numbers from 0.
    /// </summary>
    public static Expr Substring(Expr text, Expr start, Expr length) => new Substring(text, start, length);

    /// <summary>
    /// Replaces every ordinal match of <paramref name="part"/>. An empty part fails.
    /// </summary>
    public static Expr Replace(Expr text, Expr part, Expr replacement) => new Replace(text, part, replacement);

    /// <summary>
    /// How many characters <paramref name="text"/> has.
    /// </summary>
    public static Expr Length(Expr text) => new Length(text);

    /// <summary>
    /// The first element. The walk stops at 1000 elements.
    /// </summary>
    public static Expr First(Expr items) => new First(items);

    /// <summary>
    /// The last element. The walk stops at 1000 elements.
    /// </summary>
    public static Expr Last(Expr items) => new Last(items);

    /// <summary>
    /// The rest of <paramref name="items"/> from <paramref name="start"/>. The start is a whole number from 0.
    /// </summary>
    public static Expr Slice(Expr items, Expr start) => new Slice(items, start, null);

    /// <summary>
    /// <paramref name="count"/> elements of <paramref name="items"/> from <paramref name="start"/>. A count above 1000 fails.
    /// </summary>
    public static Expr Slice(Expr items, Expr start, Expr count) => new Slice(items, start, count);

    /// <summary>
    /// The first index whose element matches <paramref name="item"/>, or -1. The match is the same as <c>eq</c>.
    /// </summary>
    public static Expr IndexOf(Expr items, Expr item) => new IndexOf(items, item);

    /// <summary>
    /// The distance from zero.
    /// </summary>
    public static Expr Abs(Expr number) => new Abs(number);

    /// <summary>
    /// The nearest integer. A tie rounds away from zero.
    /// </summary>
    public static Expr Round(Expr number) => new Round(number);

    /// <summary>
    /// Keeps <paramref name="number"/> between <paramref name="low"/> and <paramref name="high"/>.
    /// </summary>
    public static Expr Clamp(Expr number, Expr low, Expr high) => new Clamp(number, low, high);

    public static Expr And(params Expr[] terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        return new All(terms);
    }

    public static Expr Or(params Expr[] terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        return new Any(terms);
    }

    public static Expr Not(Expr operand) => new Negate(operand);

    public static Expr Add(Expr left, Expr right) => new Add(left, right);

    public static Expr Sub(Expr left, Expr right) => new Subtract(left, right);

    public static Expr Mul(Expr left, Expr right) => new Mul(left, right);

    public static Expr Div(Expr left, Expr right) => new Div(left, right);

    public static Expr Concat(params Expr[] parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        return new Concat(parts);
    }

    /// <summary>
    /// Chooses <paramref name="whenTrue"/> or <paramref name="whenFalse"/>. This is a value.
    /// </summary>
    public static Expr If(Expr condition, Expr whenTrue, Expr whenFalse) => new Choose(condition, whenTrue, whenFalse);

    public static Expr Coalesce(Expr left, Expr right) => new Coalesce(left, right);

    /// <summary>
    /// Formats <paramref name="value"/> with <paramref name="style"/>. Currency takes an ISO code. Count takes a singular and a plural.
    /// </summary>
    public static Expr Format(Expr value, FormatStyle style, params Expr[] args)
    {
        ArgumentNullException.ThrowIfNull(args);
        Formats.Require(style, args.Length);
        return new Format(value, style, args);
    }

    /// <summary>
    /// Keeps the elements of <paramref name="items"/> whose <paramref name="predicate"/> is true. The element is the scope.
    /// </summary>
    public static Expr Filter(Expr items, Expr predicate) => new Filter(items, predicate);

    /// <summary>
    /// Returns <paramref name="projection"/> for each element of <paramref name="items"/>. The element is the scope.
    /// </summary>
    public static Expr Map(Expr items, Expr projection) => new Map(items, projection);

    /// <summary>
    /// Counts the elements of <paramref name="items"/>.
    /// </summary>
    public static Expr Count(Expr items) => new Count(items, null);

    /// <summary>
    /// Counts the elements of <paramref name="items"/> whose <paramref name="predicate"/> is true. The element is the scope.
    /// </summary>
    public static Expr Count(Expr items, Expr? predicate) => new Count(items, predicate);

    /// <summary>
    /// Totals the numbers in <paramref name="items"/>.
    /// </summary>
    public static Expr Sum(Expr items) => new Sum(items);

    /// <summary>
    /// The smallest number in <paramref name="items"/>.
    /// </summary>
    public static Expr Min(Expr items) => new Min(items);

    /// <summary>
    /// The largest number in <paramref name="items"/>.
    /// </summary>
    public static Expr Max(Expr items) => new Max(items);

    /// <summary>
    /// Names a token. The app resolves <paramref name="name"/> when the node renders.
    /// </summary>
    public static Expr Token(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        return new Token(name);
    }
}
