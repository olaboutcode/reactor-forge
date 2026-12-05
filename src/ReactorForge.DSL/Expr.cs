#pragma warning disable MA0048 // Cases of one union share this file.

namespace ReactorForge.DSL;

/// <summary>One formula. A string value on a node is a path. A string inside a formula is a literal.</summary>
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
    Coalesce);

/// <summary>A key path such as <c>author.city</c>.</summary>
public sealed record class Path(string Key);

/// <summary>Equal.</summary>
public sealed record class Eq(Expr Left, Expr Right);

/// <summary>Not equal.</summary>
public sealed record class Ne(Expr Left, Expr Right);

/// <summary>Less than.</summary>
public sealed record class Lt(Expr Left, Expr Right);

/// <summary>Greater than.</summary>
public sealed record class Gt(Expr Left, Expr Right);

/// <summary>All terms are true.</summary>
public sealed record class All(IReadOnlyList<Expr> Terms);

/// <summary>Any term is true.</summary>
public sealed record class Any(IReadOnlyList<Expr> Terms);

/// <summary>Negation.</summary>
public sealed record class Negate(Expr Operand);

/// <summary>Addition.</summary>
public sealed record class Add(Expr Left, Expr Right);

/// <summary>Subtraction.</summary>
public sealed record class Subtract(Expr Left, Expr Right);

/// <summary>Multiplication.</summary>
public sealed record class Mul(Expr Left, Expr Right);

/// <summary>Division.</summary>
public sealed record class Div(Expr Left, Expr Right);

/// <summary>Joins text.</summary>
public sealed record class Concat(IReadOnlyList<Expr> Parts);

/// <summary>Chooses one expression.</summary>
public sealed record class Choose(Expr Condition, Expr WhenTrue, Expr WhenFalse);

/// <summary>The left value unless it is null.</summary>
public sealed record class Coalesce(Expr Left, Expr Right);
