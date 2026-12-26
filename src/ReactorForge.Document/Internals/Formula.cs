using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace ReactorForge.Document.Internals;

/// <summary>
/// A formula lowered to postfix opcodes. Operands come before the operator.
/// </summary>
internal sealed record class Formula(
    ImmutableArray<Instruction> Steps,
    ImmutableArray<Literal> Literals,
    ImmutableArray<ImmutableArray<string>> Paths,
    ImmutableArray<Formula> Bodies)
{
    /// <summary>
    /// A formula whose nested walks are empty.
    /// </summary>
    public Formula(
        ImmutableArray<Instruction> steps,
        ImmutableArray<Literal> literals,
        ImmutableArray<ImmutableArray<string>> paths)
        : this(steps, literals, paths, [])
    {
    }

    /// <summary>
    /// State keys this formula reads. A path <c>state.expanded</c> records <c>expanded</c>.
    /// A key read only inside a nested walk is included.
    /// </summary>
    public ImmutableArray<string> StateReads { get; } = Keys(Paths, Bodies);

    /// <summary>
    /// Lowers an expression. A formula with no path becomes one literal.
    /// </summary>
    public static Formula Lower(Expr expr)
    {
        var compiled = Compile(expr);
        return compiled.Constant is { } literal
            ? FromLiteral(literal)
            : compiled.Code is Builder code
                ? code.ToFormula()
                : throw new InvalidOperationException("A lowered expression has no opcodes.");
    }

    private static ImmutableArray<string> Keys(
        ImmutableArray<ImmutableArray<string>> paths,
        ImmutableArray<Formula> bodies)
    {
        var keys = new List<string>();
        if (!paths.IsDefaultOrEmpty)
        {
            for (var index = 0; index < paths.Length; index++)
            {
                var path = paths[index];
                if (path.Length >= 2
                    && string.Equals(path[0], "state", StringComparison.Ordinal)
                    && !keys.Contains(path[1]))
                {
                    keys.Add(path[1]);
                }
            }
        }

        if (!bodies.IsDefaultOrEmpty)
        {
            for (var index = 0; index < bodies.Length; index++)
            {
                var reads = bodies[index].StateReads;
                for (var read = 0; read < reads.Length; read++)
                {
                    if (!keys.Contains(reads[read]))
                    {
                        keys.Add(reads[read]);
                    }
                }
            }
        }

        return [.. keys];
    }

    private static Formula FromLiteral(Literal literal)
    {
        var code = new Builder();
        code.Lit(literal);
        return code.ToFormula();
    }

    private static Compiled Compile(Expr expr)
    {
        return expr switch
        {
            Path path => Compiled.FromProgram(PathCode(path)),
            Literal literal => Compiled.FromConstant(literal),
            Eq eq => Binary(eq.Left, eq.Right, Opcode.Eq, static (left, right) => Equal(left, right, negate: false)),
            Ne ne => Binary(ne.Left, ne.Right, Opcode.Ne, static (left, right) => Equal(left, right, negate: true)),
            Lt lt => Binary(lt.Left, lt.Right, Opcode.Lt, static (left, right) => Order(left, right, less: true)),
            Gt gt => Binary(gt.Left, gt.Right, Opcode.Gt, static (left, right) => Order(left, right, less: false)),
            All all => List(all.Terms, Opcode.And, FoldAnd),
            Any any => List(any.Terms, Opcode.Or, FoldOr),
            Negate negate => Not(negate.Operand),
            Add add => Numeric(add.Left, add.Right, Opcode.Add, static (left, right) => left + right),
            Subtract subtract => Numeric(subtract.Left, subtract.Right, Opcode.Sub, static (left, right) => left - right),
            Mul mul => Numeric(mul.Left, mul.Right, Opcode.Mul, static (left, right) => left * right),
            Div div => Numeric(div.Left, div.Right, Opcode.Div, static (left, right) => left / right),
            Concat concat => List(concat.Parts, Opcode.Concat, FoldConcat),
            Choose choice => Choose(choice.Condition, choice.WhenTrue, choice.WhenFalse),
            Coalesce coalesce => Coalesce(coalesce.Left, coalesce.Right),
            Format format => CompileFormat(format),
            Token token => CompileToken(token),
            Filter filter => CompileWalk(filter.Items, filter.Predicate, Opcode.Filter, flag: true),
            Map map => CompileWalk(map.Items, map.Projection, Opcode.Map, flag: false),
            Count count => CompileWalk(count.Items, count.Predicate, Opcode.Count, flag: true),
            Sum sum => CompileWalk(sum.Items, null, Opcode.Sum, flag: false),
            Min min => CompileWalk(min.Items, null, Opcode.Min, flag: false),
            Max max => CompileWalk(max.Items, null, Opcode.Max, flag: false),
            Contains contains => MatchText(contains.Text, contains.Part, Opcode.Contains, static (text, part) => text.Contains(part, StringComparison.Ordinal)),
            StartsWith startsWith => MatchText(startsWith.Text, startsWith.Prefix, Opcode.StartsWith, static (text, part) => text.StartsWith(part, StringComparison.Ordinal)),
            EndsWith endsWith => MatchText(endsWith.Text, endsWith.Suffix, Opcode.EndsWith, static (text, part) => text.EndsWith(part, StringComparison.Ordinal)),
            ToLower lower => FoldUnary(lower.Text, Opcode.ToLower, LowerText),
            ToUpper upper => FoldUnary(upper.Text, Opcode.ToUpper, UpperText),
            Trim trim => FoldUnary(trim.Text, Opcode.Trim, TrimText),
            Length length => FoldUnary(length.Text, Opcode.Length, LengthText),
            Substring substring => FoldSubstring(substring),
            Replace replace => FoldReplace(replace),
            First first => FoldEdge(first.Items, Opcode.First),
            Last last => FoldEdge(last.Items, Opcode.Last),
            Slice slice => FoldSlice(slice),
            IndexOf index => FoldIndex(index),
            Abs abs => FoldUnary(abs.Value, Opcode.Abs, AbsNumber),
            Round round => FoldUnary(round.Value, Opcode.Round, RoundNumber),
            Clamp clamp => FoldClamp(clamp),
            null => throw new FormatException("An expression has no value."),
        };
    }

    private static Compiled CompileWalk(Expr items, Expr? body, Opcode opcode, bool flag)
    {
        var compiled = Compile(items);
        if (compiled.Constant is not null)
        {
            throw new FormatException($"{opcode.Name} needs an array.");
        }

        var code = new Builder();
        code.Add(compiled);
        return Attach(code, opcode, body, flag);
    }

    private static Compiled Attach(Builder code, Opcode opcode, Expr? body, bool flag)
    {
        if (body is not { } predicate)
        {
            code.Op(opcode, opcode == Opcode.Count ? -1 : 0);
            return Compiled.FromProgram(code);
        }

        var lowered = Lower(predicate);
        if (flag)
        {
            RequireFlag(lowered, opcode.Name);
        }

        code.Op(opcode, code.Body(lowered));
        return Compiled.FromProgram(code);
    }

    private static void RequireFlag(Formula body, string name)
    {
        if (body.Steps.Length == 1
            && body.Steps[0].Code == Opcode.Lit
            && body.Literals[body.Steps[0].Arg] is not Flag)
        {
            throw new FormatException($"{name} needs a boolean.");
        }
    }

    private static Builder PathCode(Path path)
    {
        var code = new Builder();
        code.Path(path.Segments);
        return code;
    }

    private static Compiled Binary(Expr left, Expr right, Opcode opcode, Func<Literal, Literal, Literal> fold)
    {
        var leftCompiled = Compile(left);
        var rightCompiled = Compile(right);
        if (leftCompiled.Constant is { } leftValue && rightCompiled.Constant is { } rightValue)
        {
            return Compiled.FromConstant(fold(leftValue, rightValue));
        }

        var code = new Builder();
        code.Add(leftCompiled);
        code.Add(rightCompiled);
        code.Op(opcode, 0);
        return Compiled.FromProgram(code);
    }

    private const int Limit = 1000;

    private static Compiled FoldUnary(Expr operand, Opcode opcode, Func<Literal, Literal> fold)
    {
        var compiled = Compile(operand);
        if (compiled.Constant is { } literal)
        {
            return Compiled.FromConstant(fold(literal));
        }

        var code = new Builder();
        code.Add(compiled);
        code.Op(opcode, 0);
        return Compiled.FromProgram(code);
    }

    private static Literal LowerText(Literal literal) =>
        literal is Text text
            ? new Literal(new Text(text.Value.ToLowerInvariant()))
            : throw new FormatException("toLower needs text.");

    private static Literal UpperText(Literal literal) =>
        literal is Text text
            ? new Literal(new Text(text.Value.ToUpperInvariant()))
            : throw new FormatException("toUpper needs text.");

    private static Literal TrimText(Literal literal) =>
        literal is Text text
            ? new Literal(new Text(text.Value.Trim()))
            : throw new FormatException("trim needs text.");

    private static Literal LengthText(Literal literal) =>
        literal is Text text
            ? new Literal(new Number(text.Value.Length))
            : throw new FormatException("length needs text.");

    private static Literal AbsNumber(Literal literal) =>
        literal is Number number && double.IsFinite(number.Value)
            ? new Literal(new Number(Math.Abs(number.Value)))
            : throw new FormatException("abs needs numbers.");

    private static Literal RoundNumber(Literal literal) =>
        literal is Number number && double.IsFinite(number.Value)
            ? new Literal(new Number(Math.Round(number.Value, MidpointRounding.AwayFromZero)))
            : throw new FormatException("round needs numbers.");

    private static Compiled FoldSubstring(Substring call)
    {
        var text = Compile(call.Text);
        var start = Compile(call.Start);
        var length = call.Length is { } extra ? Compile(extra) : (Compiled?)null;
        var textValue = Characters(text.Constant, "substring");
        var startValue = WholeOrNull(start.Constant, "substring");
        var lengthValue = length is { } span ? WholeOrNull(span.Constant, "substring") : null;
        if (textValue is { } value && startValue is { } origin && (length is null || lengthValue is { }))
        {
            var count = lengthValue ?? value.Length - origin;
            return Compiled.FromConstant(new Literal(new Text(Cut(value, origin, count))));
        }

        var code = new Builder();
        code.Add(text);
        code.Add(start);
        if (length is { } compiled)
        {
            code.Add(compiled);
        }

        code.Op(Opcode.Substring, length is null ? 2 : 3);
        return Compiled.FromProgram(code);
    }

    private static Compiled FoldReplace(Replace call)
    {
        var text = Compile(call.Text);
        var part = Compile(call.Part);
        var replacement = Compile(call.Replacement);
        var textValue = Characters(text.Constant, "replace");
        var partValue = Characters(part.Constant, "replace");
        var nextValue = Characters(replacement.Constant, "replace");
        if (partValue is { Length: 0 })
        {
            throw new FormatException("replace needs a part.");
        }

        if (textValue is { } value && partValue is { } sought && nextValue is { } next)
        {
            return Compiled.FromConstant(new Literal(new Text(value.Replace(sought, next, StringComparison.Ordinal))));
        }

        var code = new Builder();
        code.Add(text);
        code.Add(part);
        code.Add(replacement);
        code.Op(Opcode.Replace, 3);
        return Compiled.FromProgram(code);
    }

    private static Compiled FoldEdge(Expr items, Opcode opcode)
    {
        var compiled = Compile(items);
        if (compiled.Constant is not null)
        {
            throw new FormatException($"{opcode.Name} needs an array.");
        }

        var code = new Builder();
        code.Add(compiled);
        code.Op(opcode, 0);
        return Compiled.FromProgram(code);
    }

    private static Compiled FoldSlice(Slice call)
    {
        var items = Compile(call.Items);
        if (items.Constant is not null)
        {
            throw new FormatException("slice needs an array.");
        }

        var start = Compile(call.Start);
        _ = WholeOrNull(start.Constant, "slice");
        Compiled? count = null;
        if (call.Count is { } extra)
        {
            count = Compile(extra);
            var size = WholeOrNull(count.Value.Constant, "slice");
            if (size > Limit)
            {
                throw new FormatException($"slice accepts at most {Limit} elements.");
            }
        }

        var code = new Builder();
        code.Add(items);
        code.Add(start);
        if (count is { } compiled)
        {
            code.Add(compiled);
        }

        code.Op(Opcode.Slice, count is null ? 2 : 3);
        return Compiled.FromProgram(code);
    }

    private static Compiled FoldIndex(IndexOf call)
    {
        var items = Compile(call.Items);
        if (items.Constant is not null)
        {
            throw new FormatException("indexOf needs an array.");
        }

        var code = new Builder();
        code.Add(items);
        code.Add(Compile(call.Value));
        code.Op(Opcode.IndexOf, 0);
        return Compiled.FromProgram(code);
    }

    private static Compiled FoldClamp(Clamp call)
    {
        var value = Compile(call.Value);
        var low = Compile(call.Low);
        var high = Compile(call.High);
        var valueNumber = Finite(value.Constant, "clamp");
        var lowNumber = Finite(low.Constant, "clamp");
        var highNumber = Finite(high.Constant, "clamp");
        if (lowNumber is { } floor && highNumber is { } ceiling && floor > ceiling)
        {
            throw new FormatException("clamp needs a range.");
        }

        if (valueNumber is { } number && lowNumber is { } least && highNumber is { } most)
        {
            var bounded = number < least ? least : number > most ? most : number;
            return Compiled.FromConstant(new Literal(new Number(bounded)));
        }

        var code = new Builder();
        code.Add(value);
        code.Add(low);
        code.Add(high);
        code.Op(Opcode.Clamp, 3);
        return Compiled.FromProgram(code);
    }

    private static string? Characters(Literal? literal, string name) =>
        literal is null ? null
        : literal is Text text ? text.Value
        : throw new FormatException($"{name} needs text.");

    private static double? Finite(Literal? literal, string name) =>
        literal is null ? null
        : literal is Number number && double.IsFinite(number.Value) ? number.Value
        : throw new FormatException($"{name} needs numbers.");

    private static int? WholeOrNull(Literal? literal, string name) =>
        literal is { } value ? Whole(value, name) : null;

    private static int Whole(Literal literal, string name) =>
        literal is Number number
            && double.IsFinite(number.Value)
            && number.Value == Math.Truncate(number.Value)
            && number.Value >= 0
            && number.Value <= int.MaxValue
            ? (int)number.Value
            : throw new FormatException($"{name} needs a whole number.");

    private static string Cut(string text, int start, int count)
    {
        return start > text.Length || count < 0 || (long)start + count > text.Length
            ? throw new FormatException("substring is outside the text.")
            : text.Substring(start, count);
    }

    private static Compiled MatchText(Expr left, Expr right, Opcode opcode, Func<string, string, bool> test)
    {
        return Binary(left, right, opcode, (leftValue, rightValue) =>
            leftValue is not Text text || rightValue is not Text part
                ? throw new FormatException($"{opcode.Name} needs text.")
                : new Literal(new Flag(test(text.Value, part.Value))));
    }

    private static Compiled Numeric(Expr left, Expr right, Opcode opcode, Func<double, double, double> calculate)
    {
        return Binary(left, right, opcode, (leftValue, rightValue) =>
            leftValue is not Number leftNumber || rightValue is not Number rightNumber
                ? throw new FormatException($"{opcode.Name} needs numbers.")
                : opcode == Opcode.Div && rightNumber.Value is 0
                    ? throw new FormatException("div needs a non-zero number.")
                    : new Literal(new Number(calculate(leftNumber.Value, rightNumber.Value))));
    }

    private static Compiled List(IReadOnlyList<Expr> terms, Opcode opcode, Func<IReadOnlyList<Literal>, Literal> fold)
    {
        var compiled = new Compiled[terms.Count];
        var constants = new Literal[terms.Count];
        var allConstant = true;
        for (var index = 0; index < terms.Count; index++)
        {
            compiled[index] = Compile(terms[index]);
            if (compiled[index].Constant is { } literal)
            {
                constants[index] = literal;
            }
            else
            {
                allConstant = false;
            }
        }

        if (allConstant)
        {
            return Compiled.FromConstant(fold(constants));
        }

        var code = new Builder();
        foreach (var term in compiled)
        {
            code.Add(term);
        }

        code.Op(opcode, terms.Count);
        return Compiled.FromProgram(code);
    }

    private static Compiled Not(Expr operand)
    {
        var compiled = Compile(operand);
        if (compiled.Constant is { } literal)
        {
            return literal is Flag flag
                ? Compiled.FromConstant(new Literal(new Flag(!flag.Value)))
                : throw new FormatException("not needs a boolean.");
        }

        var code = new Builder();
        code.Add(compiled);
        code.Op(Opcode.Not, 0);
        return Compiled.FromProgram(code);
    }

    private static Compiled Choose(Expr condition, Expr whenTrue, Expr whenFalse)
    {
        var compiled = Compile(condition);
        if (compiled.Constant is { } literal)
        {
            return literal is Flag flag
                ? Compile(flag.Value ? whenTrue : whenFalse)
                : throw new FormatException("if needs a boolean.");
        }

        var code = new Builder();
        code.Add(compiled);
        code.Add(Compile(whenTrue));
        code.Add(Compile(whenFalse));
        code.Op(Opcode.If, 0);
        return Compiled.FromProgram(code);
    }

    private static Compiled CompileFormat(Format format)
    {
        var value = Compile(format.Value);
        var args = new Compiled[format.Args.Count];
        var constants = new Literal[format.Args.Count];
        var folded = value.Constant is not null;
        for (var index = 0; index < format.Args.Count; index++)
        {
            args[index] = Compile(format.Args[index]);
            if (args[index].Constant is { } literal)
            {
                constants[index] = literal;
            }
            else
            {
                folded = false;
            }
        }

        Formats.Require(format.Style, format.Args.Count);
        if (folded && value.Constant is { } literalValue)
        {
            var text = Formats.Apply(format.Style, literalValue, constants, CultureInfo.CurrentCulture);
            return Compiled.FromConstant(new Literal(new Text(text)));
        }

        var code = new Builder();
        code.Add(value);
        code.Lit(new Literal(new Text(Formats.Name(format.Style))));
        foreach (var arg in args)
        {
            code.Add(arg);
        }

        code.Op(Opcode.Format, format.Args.Count + 2);
        return Compiled.FromProgram(code);
    }

    // A token has no path, and it is not folded. Render reads the app map, so a later map changes the literal.
    private static Compiled CompileToken(Token token)
    {
        if (string.IsNullOrEmpty(token.Name))
        {
            throw new FormatException("token needs a name.");
        }

        var code = new Builder();
        code.Token(token.Name);
        return Compiled.FromProgram(code);
    }

    private static Compiled Coalesce(Expr left, Expr right)
    {
        var leftCompiled = Compile(left);
        if (leftCompiled.Constant is { } literal)
        {
            return Compiled.FromConstant(literal);
        }

        var code = new Builder();
        code.Add(leftCompiled);
        code.Add(Compile(right));
        code.Op(Opcode.Coalesce, 0);
        return Compiled.FromProgram(code);
    }

    private static Literal Equal(Literal left, Literal right, bool negate)
    {
        var same = left switch
        {
            Text text when right is Text other => string.Equals(text.Value, other.Value, StringComparison.Ordinal),
            Number number when right is Number other => number.Value == other.Value,
            Flag flag when right is Flag other => flag.Value == other.Value,
            _ => false,
        };
        return new Literal(new Flag(negate ? !same : same));
    }

    private static Literal Order(Literal left, Literal right, bool less)
    {
        if (left is not Number leftNumber || right is not Number rightNumber)
        {
            throw new FormatException("lt and gt need numbers.");
        }

        var result = less ? leftNumber.Value < rightNumber.Value : leftNumber.Value > rightNumber.Value;
        return new Literal(new Flag(result));
    }

    private static Literal FoldConcat(IReadOnlyList<Literal> parts)
    {
        var text = new StringBuilder();
        foreach (var part in parts)
        {
            if (part is not Text textPart)
            {
                throw new FormatException("concat needs text.");
            }

            text.Append(textPart.Value);
        }

        return new Literal(new Text(text.ToString()));
    }

    private static Literal FoldAnd(IReadOnlyList<Literal> terms) => FoldFlags(terms, and: true);

    private static Literal FoldOr(IReadOnlyList<Literal> terms) => FoldFlags(terms, and: false);

    private static Literal FoldFlags(IReadOnlyList<Literal> terms, bool and)
    {
        var result = and;
        foreach (var term in terms)
        {
            if (term is not Flag flag)
            {
                throw new FormatException(and ? "and needs booleans." : "or needs booleans.");
            }

            result = and ? result && flag.Value : result || flag.Value;
        }

        return new Literal(new Flag(result));
    }

    private readonly struct Compiled
    {
        private Compiled(Literal? constant, Builder? code)
        {
            Constant = constant;
            Code = code;
        }

        public Literal? Constant { get; }

        public Builder? Code { get; }

        public static Compiled FromConstant(Literal literal) => new(literal, null);

        public static Compiled FromProgram(Builder code) => new(null, code);
    }

    private sealed class Builder
    {
        private readonly List<Instruction> steps = [];
        private readonly List<Literal> literals = [];
        private readonly List<ImmutableArray<string>> paths = [];
        private readonly List<Formula> bodies = [];

        public void Path(ImmutableArray<string> segments)
        {
            paths.Add(segments);
            steps.Add(new Instruction(Opcode.Path, paths.Count - 1));
        }

        public void Lit(Literal literal)
        {
            literals.Add(literal);
            steps.Add(new Instruction(Opcode.Lit, literals.Count - 1));
        }

        public void Token(string name)
        {
            literals.Add(new Literal(new Text(name)));
            steps.Add(new Instruction(Opcode.Token, literals.Count - 1));
        }

        public int Body(Formula formula)
        {
            bodies.Add(formula);
            return bodies.Count - 1;
        }

        public void Op(Opcode code, int arg) => steps.Add(new Instruction(code, arg));

        public void Add(Compiled compiled)
        {
            if (compiled.Constant is { } literal)
            {
                Lit(literal);
                return;
            }

            if (compiled.Code is not Builder code)
            {
                throw new InvalidOperationException("A lowered expression has no opcodes.");
            }

            Append(code);
        }

        public Formula ToFormula() => new([.. steps], [.. literals], [.. paths], [.. bodies]);

        private void Append(Builder child)
        {
            var literalBase = literals.Count;
            var pathBase = paths.Count;
            var bodyBase = bodies.Count;
            literals.AddRange(child.literals);
            paths.AddRange(child.paths);
            bodies.AddRange(child.bodies);
            foreach (var step in child.steps)
            {
                steps.Add(new Instruction(step.Code, Shift(step, literalBase, pathBase, bodyBase)));
            }
        }

        private static int Shift(Instruction step, int literalBase, int pathBase, int bodyBase)
        {
            var body = step.Arg >= 0
                && (step.Code == Opcode.Filter || step.Code == Opcode.Map || step.Code == Opcode.Count);
            return step.Code == Opcode.Lit || step.Code == Opcode.Token
                ? step.Arg + literalBase
                : step.Code == Opcode.Path
                    ? step.Arg + pathBase
                    : body
                        ? step.Arg + bodyBase
                        : step.Arg;
        }
    }
}
