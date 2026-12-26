#pragma warning disable MA0048 // Cases of one union share this file.

using System.Collections.Immutable;

namespace ReactorForge.Document;

/// <summary>
/// One formula. A string value on a node is a path. A string inside a formula is a literal.
/// </summary>
public readonly union Expr(
    Path,
    Literal,
    Eq,
    Ne,
    Lt,
    Gt,
    All,
    Any,
    Negate,
    Add,
    Subtract,
    Mul,
    Div,
    Concat,
    Choose,
    Coalesce,
    Format,
    Token,
    Filter,
    Map,
    Count,
    Sum,
    Min,
    Max,
    Contains,
    StartsWith,
    EndsWith,
    ToLower,
    ToUpper,
    Trim,
    Substring,
    Replace,
    Length,
    First,
    Last,
    Slice,
    IndexOf,
    Abs,
    Round,
    Clamp);

/// <summary>
/// A key path such as <c>author.city</c>. <see cref="Segments"/> is split once.
/// </summary>
public sealed record class Path(string Key)
{
    /// <summary>
    /// The key split on <c>.</c>. <c>author.city</c> is <c>author</c>, then <c>city</c>.
    /// </summary>
    public ImmutableArray<string> Segments { get; } = Split(Key);

    private static ImmutableArray<string> Split(string key)
    {
        var count = 1;
        for (var index = 0; index < key.Length; index++)
        {
            if (key[index] is '.')
            {
                count++;
            }
        }

        var segments = new string[count];
        var start = 0;
        var written = 0;
        for (var index = 0; index <= key.Length; index++)
        {
            if (index != key.Length && key[index] is not '.')
            {
                continue;
            }

            if (index == start)
            {
                throw new FormatException($"'{key}' has an empty key segment.");
            }

            segments[written] = key[start..index];
            written++;
            start = index + 1;
        }

        return ImmutableArray.Create(segments);
    }
}

/// <summary>
/// Equal.
/// </summary>
public sealed record class Eq(Expr Left, Expr Right);

/// <summary>
/// Not equal.
/// </summary>
public sealed record class Ne(Expr Left, Expr Right);

/// <summary>
/// Less than.
/// </summary>
public sealed record class Lt(Expr Left, Expr Right);

/// <summary>
/// Greater than.
/// </summary>
public sealed record class Gt(Expr Left, Expr Right);

/// <summary>
/// All terms are true.
/// </summary>
public sealed record class All(IReadOnlyList<Expr> Terms);

/// <summary>
/// Any term is true.
/// </summary>
public sealed record class Any(IReadOnlyList<Expr> Terms);

/// <summary>
/// Negation.
/// </summary>
public sealed record class Negate(Expr Operand);

/// <summary>
/// Addition.
/// </summary>
public sealed record class Add(Expr Left, Expr Right);

/// <summary>
/// Subtraction.
/// </summary>
public sealed record class Subtract(Expr Left, Expr Right);

/// <summary>
/// Multiplication.
/// </summary>
public sealed record class Mul(Expr Left, Expr Right);

/// <summary>
/// Division.
/// </summary>
public sealed record class Div(Expr Left, Expr Right);

/// <summary>
/// Joins text.
/// </summary>
public sealed record class Concat(IReadOnlyList<Expr> Parts);

/// <summary>
/// Chooses one expression.
/// </summary>
public sealed record class Choose(Expr Condition, Expr WhenTrue, Expr WhenFalse);

/// <summary>
/// The left value unless it is null.
/// </summary>
public sealed record class Coalesce(Expr Left, Expr Right);

/// <summary>
/// Formats a value as a date, a time, a number, a currency, a percent, or a count.
/// </summary>
public sealed record class Format(Expr Value, FormatStyle Style, IReadOnlyList<Expr> Args);

/// <summary>
/// A token name. The app resolves it when the node renders.
/// </summary>
public sealed record class Token(string Name);

/// <summary>
/// The elements whose predicate is true. The element is the scope. The walk stops at 1000 elements.
/// </summary>
public sealed record class Filter(Expr Items, Expr Predicate);

/// <summary>
/// One value per element. The element is the scope. The walk stops at 1000 elements.
/// </summary>
public sealed record class Map(Expr Items, Expr Projection);

/// <summary>
/// How many elements there are, or how many match <paramref name="Predicate"/>. The walk stops at 1000 elements.
/// </summary>
public sealed record class Count(Expr Items, Expr? Predicate);

/// <summary>
/// The total of an array of numbers. The walk stops at 1000 elements.
/// </summary>
public sealed record class Sum(Expr Items);

/// <summary>
/// The smallest number in an array. The walk stops at 1000 elements.
/// </summary>
public sealed record class Min(Expr Items);

/// <summary>
/// The largest number in an array. The walk stops at 1000 elements.
/// </summary>
public sealed record class Max(Expr Items);

/// <summary>
/// True when <see cref="Text"/> contains <see cref="Part"/>. The check is ordinal.
/// </summary>
public sealed record class Contains(Expr Text, Expr Part);

/// <summary>
/// True when <see cref="Text"/> starts with <see cref="Prefix"/>. The check is ordinal.
/// </summary>
public sealed record class StartsWith(Expr Text, Expr Prefix);

/// <summary>
/// True when <see cref="Text"/> ends with <see cref="Suffix"/>. The check is ordinal.
/// </summary>
public sealed record class EndsWith(Expr Text, Expr Suffix);

/// <summary>
/// Lowercase text. The mapping uses the invariant culture.
/// </summary>
public sealed record class ToLower(Expr Text);

/// <summary>
/// Uppercase text. The mapping uses the invariant culture.
/// </summary>
public sealed record class ToUpper(Expr Text);

/// <summary>
/// Text with whitespace removed from both ends.
/// </summary>
public sealed record class Trim(Expr Text);

/// <summary>
/// A piece of <see cref="Text"/> from <see cref="Start"/>. <see cref="Length"/> is the piece length, or the rest of the text.
/// </summary>
public sealed record class Substring(Expr Text, Expr Start, Expr? Length);

/// <summary>
/// <see cref="Text"/> with every ordinal match of <see cref="Part"/> replaced by <see cref="Replacement"/>.
/// </summary>
public sealed record class Replace(Expr Text, Expr Part, Expr Replacement);

/// <summary>
/// How many characters <see cref="Text"/> has.
/// </summary>
public sealed record class Length(Expr Text);

/// <summary>
/// The first element. The walk stops at 1000 elements.
/// </summary>
public sealed record class First(Expr Items);

/// <summary>
/// The last element. The walk stops at 1000 elements.
/// </summary>
public sealed record class Last(Expr Items);

/// <summary>
/// Elements from <see cref="Start"/>. <see cref="Count"/> is how many, or the rest. The walk stops at 1000 elements.
/// </summary>
public sealed record class Slice(Expr Items, Expr Start, Expr? Count);

/// <summary>
/// The first index whose value matches <see cref="Value"/>, or -1. The match is the same as <c>eq</c>. The walk stops at 1000 elements.
/// </summary>
public sealed record class IndexOf(Expr Items, Expr Value);

/// <summary>
/// The distance from zero.
/// </summary>
public sealed record class Abs(Expr Value);

/// <summary>
/// The nearest integer. A tie rounds away from zero.
/// </summary>
public sealed record class Round(Expr Value);

/// <summary>
/// <see cref="Value"/> kept between <see cref="Low"/> and <see cref="High"/>.
/// </summary>
public sealed record class Clamp(Expr Value, Expr Low, Expr High);
