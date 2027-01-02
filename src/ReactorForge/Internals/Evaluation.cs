using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReactorForge.Internals;

/// <summary>
/// Runs a postfix formula against a row. A path that starts with <c>state</c> reads the screen bag.
/// One render remembers a non-state path on the scope object it already read.
/// </summary>
internal static class Evaluation
{
    [ThreadStatic]
    private static ConditionalWeakTable<JsonNode, Dictionary<string, JsonNode?>>? _paths;

    internal static ConditionalWeakTable<JsonNode, Dictionary<string, JsonNode?>>? Begin()
    {
        var previous = _paths;
        _paths = [];
        return previous;
    }

    internal static void End(ConditionalWeakTable<JsonNode, Dictionary<string, JsonNode?>>? previous) =>
        _paths = previous;
    public static JsonNode? Run(Formula formula, JsonNode? scope, ScreenState? state = null)
    {
        ArgumentNullException.ThrowIfNull(formula);
        if (formula.Steps.IsDefaultOrEmpty)
        {
            return null;
        }

        var stack = new JsonNode?[formula.Steps.Length];
        var top = 0;
        foreach (var step in formula.Steps)
        {
            // Apply pops operands, so the slot is chosen after it returns.
            var value = Apply(formula, step, stack, ref top, scope, state);
            stack[top] = value;
            top++;
        }

        return top == 1
            ? stack[0]
            : throw new InvalidOperationException("A formula did not leave one value.");
    }

    public static bool IsTrue(JsonNode? value) => IsTrue(value, "when");

    public static bool IsTrue(JsonNode? value, string field)
    {
        return TryFlag(value, out var flag)
            ? flag
            : throw new FormatException($"{field} needs a boolean.");
    }

    private static JsonNode? Apply(
        Formula formula,
        Instruction step,
        JsonNode?[] stack,
        ref int top,
        JsonNode? scope,
        ScreenState? state)
    {
        var code = step.Code;
        return code == Opcode.Path ? Read(scope, formula.Paths[step.Arg], state)
            : code == Opcode.Lit ? FromLiteral(formula.Literals[step.Arg])
            : code == Opcode.Token ? TokenValue(formula.Literals[step.Arg])
            : code == Opcode.Not ? Not(Pop(stack, ref top))
            : TryScalar(step, stack, ref top, out var scalar) ? scalar
            : Rest(formula, step, stack, ref top, state);
    }

    private static JsonNode? Rest(
        Formula formula,
        Instruction step,
        JsonNode?[] stack,
        ref int top,
        ScreenState? state)
    {
        var code = step.Code;
        if (code == Opcode.If)
        {
            var whenFalse = Pop(stack, ref top);
            var whenTrue = Pop(stack, ref top);
            return Choose(Pop(stack, ref top), whenTrue, whenFalse);
        }

        if (code == Opcode.Coalesce)
        {
            var fallback = Pop(stack, ref top);
            var preferred = Pop(stack, ref top);
            return IsNull(preferred) ? fallback : preferred;
        }

        if (code == Opcode.Concat)
        {
            return Join(Take(stack, ref top, step.Arg));
        }

        if (code == Opcode.Format)
        {
            return Formatted(Take(stack, ref top, step.Arg));
        }

        if (code == Opcode.And || code == Opcode.Or)
        {
            return Combine(Take(stack, ref top, step.Arg), and: code == Opcode.And);
        }

        if (code == Opcode.Filter || code == Opcode.Map || code == Opcode.Count || code == Opcode.Sum || code == Opcode.Min || code == Opcode.Max)
        {
            return Aggregate(formula, step, Pop(stack, ref top), state);
        }

        var right = Pop(stack, ref top);
        var left = Pop(stack, ref top);
        return Binary(code, left, right);
    }

    private static JsonValue? Binary(Opcode code, JsonNode? left, JsonNode? right)
    {
        return code == Opcode.Eq ? Compare(left, right, negate: false)
            : code == Opcode.Ne ? Compare(left, right, negate: true)
            : code == Opcode.Lt ? Order(left, right, less: true)
            : code == Opcode.Gt ? Order(left, right, less: false)
            : code == Opcode.Contains ? TextMatch(left, right, code, static (text, part) => text.Contains(part, StringComparison.Ordinal))
            : code == Opcode.StartsWith ? TextMatch(left, right, code, static (text, part) => text.StartsWith(part, StringComparison.Ordinal))
            : code == Opcode.EndsWith ? TextMatch(left, right, code, static (text, part) => text.EndsWith(part, StringComparison.Ordinal))
            : code == Opcode.Add ? Calculate(left, right, code, static (one, other) => one + other)
            : code == Opcode.Sub ? Calculate(left, right, code, static (one, other) => one - other)
            : code == Opcode.Mul ? Calculate(left, right, code, static (one, other) => one * other)
            : code == Opcode.Div ? Calculate(left, right, code, static (one, other) => one / other)
            : throw new InvalidOperationException($"No evaluator is registered for '{code.Name}'.");
    }

    internal static JsonNode? Read(JsonNode? node, IReadOnlyList<string> segments, ScreenState? state = null)
    {
        if (segments.Count > 0 && string.Equals(segments[0], "state", StringComparison.Ordinal))
        {
            if (segments.Count > 1)
            {
                RenderFrame.Current?.Note(segments[1]);
            }

            return Walk(segments.Count == 1 ? null : state?.Read(segments[1]), segments, 2);
        }

        if (node is null || _paths is null)
        {
            return Walk(node, segments, 0);
        }

        if (!_paths.TryGetValue(node, out var map))
        {
            map = [with(StringComparer.Ordinal)];
            _paths.Add(node, map);
        }

        var key = string.Join('\u001f', segments);
        if (map.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var read = Walk(node, segments, 0);
        map[key] = read;
        return read;
    }

    private static JsonNode? Walk(JsonNode? node, IReadOnlyList<string> segments, int start)
    {
        for (var index = start; index < segments.Count; index++)
        {
            if (node is not JsonObject item)
            {
                return null;
            }

            node = item[segments[index]];
        }

        return node;
    }

    private static JsonValue TokenValue(Literal literal)
    {
        return literal is Text { Value: { Length: > 0 } name }
            ? JsonValue.Create(Tokens.Resolve(name)) ?? throw new FormatException("token needs a name.")
            : throw new FormatException("token needs a name.");
    }

    private static JsonValue FromLiteral(Literal literal)
    {
        return literal switch
        {
            Text text => JsonValue.Create(text.Value),
            Number number => JsonValue.Create(number.Value),
            Flag flag => JsonValue.Create(flag.Value),
            _ => null,
        } ?? throw new FormatException("A literal has no value.");
    }

    private static JsonNode? Pop(JsonNode?[] stack, ref int top)
    {
        return top > 0
            ? stack[--top]
            : throw new InvalidOperationException("A formula opcode is missing an operand.");
    }

    private static JsonNode?[] Take(JsonNode?[] stack, ref int top, int count)
    {
        var terms = new JsonNode?[count];
        for (var index = count - 1; index >= 0; index--)
        {
            terms[index] = Pop(stack, ref top);
        }

        return terms;
    }

    private const int Limit = 1000;

    private static JsonNode? Aggregate(Formula formula, Instruction step, JsonNode? items, ScreenState? state)
    {
        var array = Items(step.Code.Name, items);
        return step.Code == Opcode.Filter || step.Code == Opcode.Map
            ? Project(formula, step, array, state)
            : step.Code == Opcode.Count
                ? JsonValue.Create(step.Arg < 0 ? array.Count : Matches(formula, step.Arg, array, state))
                : Reduce(step.Code, array);
    }

    private static JsonValue Reduce(Opcode code, JsonArray array)
    {
        return code == Opcode.Sum
            ? Total(array)
            : code == Opcode.Min
                ? Extreme(array, "min", less: true)
                : code == Opcode.Max
                    ? Extreme(array, "max", less: false)
                    : throw new InvalidOperationException($"No evaluator is registered for '{code.Name}'.");
    }

    private static JsonValue Extreme(JsonArray array, string name, bool less)
    {
        if (array.Count == 0 || !TryNumber(array[0], out var best))
        {
            throw new FormatException(array.Count == 0 ? $"{name} needs an element." : $"{name} needs numbers.");
        }

        for (var index = 1; index < array.Count; index++)
        {
            if (!TryNumber(array[index], out var number))
            {
                throw new FormatException($"{name} needs numbers.");
            }

            best = (less ? number < best : number > best) ? number : best;
        }

        return JsonValue.Create(best) ?? throw new FormatException($"{name} needs numbers.");
    }

    private static JsonArray Items(string name, JsonNode? items)
    {
        return items is not JsonArray array
            ? throw new FormatException($"{name} needs an array.")
            : array.Count > Limit
                ? throw new FormatException($"{name} accepts at most {Limit} elements.")
                : array;
    }

    private static JsonArray Project(Formula formula, Instruction step, JsonArray array, ScreenState? state)
    {
        var body = Body(formula, step.Arg);
        var keep = step.Code == Opcode.Filter;
        var result = new JsonArray();
        for (var index = 0; index < array.Count; index++)
        {
            var element = array[index];
            if (keep && !IsTrue(Run(body, element, state), step.Code.Name))
            {
                continue;
            }

            Copy(result, keep ? element : Run(body, element, state));
        }

        return result;
    }

    private static int Matches(Formula formula, int body, JsonArray array, ScreenState? state)
    {
        var predicate = Body(formula, body);
        var matches = 0;
        for (var index = 0; index < array.Count; index++)
        {
            if (IsTrue(Run(predicate, array[index], state), "count"))
            {
                matches++;
            }
        }

        return matches;
    }

    private static JsonValue Total(JsonArray array)
    {
        var total = 0d;
        for (var index = 0; index < array.Count; index++)
        {
            if (!TryNumber(array[index], out var number))
            {
                throw new FormatException("sum needs numbers.");
            }

            total += number;
        }

        return JsonValue.Create(total) ?? throw new FormatException("sum needs numbers.");
    }

    private static Formula Body(Formula formula, int index)
    {
        return index >= 0 && index < formula.Bodies.Length
            ? formula.Bodies[index]
            : throw new InvalidOperationException("A formula opcode is missing an operand.");
    }

    private static void Copy(JsonArray target, JsonNode? value)
    {
        if (value is null)
        {
            target.Add(null);
            return;
        }

        target.Add(value.DeepClone());
    }

    private static JsonValue Not(JsonNode? operand)
    {
        return TryFlag(operand, out var flag)
            ? JsonValue.Create(!flag)
            : throw new FormatException("not needs a boolean.");
    }

    private static JsonNode? Choose(JsonNode? condition, JsonNode? whenTrue, JsonNode? whenFalse)
    {
        return TryFlag(condition, out var flag)
            ? flag ? whenTrue : whenFalse
            : throw new FormatException("if needs a boolean.");
    }

    private static JsonValue Compare(JsonNode? left, JsonNode? right, bool negate)
    {
        var same = Same(left, right);
        return JsonValue.Create(negate ? !same : same);
    }

    private static bool Same(JsonNode? left, JsonNode? right)
    {
        return IsNull(left) || IsNull(right)
            ? IsNull(left) && IsNull(right)
            : TryText(left, out var leftText) && TryText(right, out var rightText)
                ? string.Equals(leftText, rightText, StringComparison.Ordinal)
                : TryNumber(left, out var leftNumber) && TryNumber(right, out var rightNumber)
                    ? leftNumber == rightNumber
                    : TryFlag(left, out var leftFlag) && TryFlag(right, out var rightFlag) && leftFlag == rightFlag;
    }

    private static JsonValue TextMatch(JsonNode? text, JsonNode? part, Opcode code, Func<string, string, bool> test)
    {
        return !TryText(text, out var value) || !TryText(part, out var sought)
            ? throw new FormatException($"{code.Name} needs text.")
            : JsonValue.Create(test(value, sought));
    }

    private static JsonValue Order(JsonNode? left, JsonNode? right, bool less)
    {
        return !TryNumber(left, out var leftNumber) || !TryNumber(right, out var rightNumber)
            ? throw new FormatException("lt and gt need numbers.")
            : JsonValue.Create(less ? leftNumber < rightNumber : leftNumber > rightNumber);
    }

    private static JsonValue Calculate(
        JsonNode? left,
        JsonNode? right,
        Opcode opcode,
        Func<double, double, double> calculate)
    {
        return !TryNumber(left, out var leftNumber) || !TryNumber(right, out var rightNumber)
            ? throw new FormatException($"{opcode.Name} needs numbers.")
            : opcode == Opcode.Div && rightNumber == 0
                ? throw new FormatException("div needs a non-zero number.")
                : JsonValue.Create(calculate(leftNumber, rightNumber));
    }

    private static JsonValue Formatted(JsonNode?[] terms)
    {
        if (terms.Length < 2 || !TryText(terms[1], out var style))
        {
            throw new FormatException("format needs a style.");
        }

        var args = new JsonNode?[terms.Length - 2];
        for (var index = 0; index < args.Length; index++)
        {
            args[index] = terms[index + 2];
        }

        return JsonValue.Create(Formats.Apply(style, terms[0], args, CultureInfo.CurrentCulture))
            ?? throw new FormatException("format needs a value.");
    }

    private static JsonValue Join(JsonNode?[] parts)
    {
        var text = new StringBuilder();
        foreach (var part in parts)
        {
            if (!TryText(part, out var value))
            {
                throw new FormatException("concat needs text.");
            }

            text.Append(value);
        }

        return JsonValue.Create(text.ToString());
    }

    private static JsonValue Combine(JsonNode?[] terms, bool and)
    {
        var result = and;
        foreach (var term in terms)
        {
            if (!TryFlag(term, out var flag))
            {
                throw new FormatException(and ? "and needs booleans." : "or needs booleans.");
            }

            result = and ? result && flag : result || flag;
        }

        return JsonValue.Create(result);
    }

    private static bool IsNull(JsonNode? node) =>
        node is null || node is JsonValue value && value.GetValueKind() is JsonValueKind.Null;

    private static bool TryText(JsonNode? node, out string value)
    {
        if (node is JsonValue json && json.TryGetValue(out string? text) && text is not null)
        {
            value = text;
            return true;
        }

        value = "";
        return false;
    }

    private static bool TryNumber(JsonNode? node, out double value)
    {
        if (node is not JsonValue json)
        {
            value = 0;
            return false;
        }

        if (json.TryGetValue(out value))
        {
            return true;
        }

        if (json.TryGetValue(out int whole))
        {
            value = whole;
            return true;
        }

        value = 0;
        return false;
    }

    private static bool TryFlag(JsonNode? node, out bool value)
    {
        if (node is JsonValue json && json.TryGetValue(out value))
        {
            return true;
        }

        value = false;
        return false;
    }

    private static bool TryScalar(Instruction step, JsonNode?[] stack, ref int top, out JsonNode? value)
    {
        var code = step.Code;
        if (code == Opcode.ToLower || code == Opcode.ToUpper || code == Opcode.Trim || code == Opcode.Length)
        {
            value = TextCall(code, Pop(stack, ref top));
            return true;
        }

        if (code == Opcode.Abs || code == Opcode.Round)
        {
            value = NumberCall(code, Pop(stack, ref top));
            return true;
        }

        if (code == Opcode.First || code == Opcode.Last)
        {
            value = Edge(code.Name, Pop(stack, ref top), code == Opcode.First);
            return true;
        }

        if (code == Opcode.IndexOf)
        {
            var sought = Pop(stack, ref top);
            value = Find(Pop(stack, ref top), sought);
            return true;
        }

        if (code == Opcode.Substring || code == Opcode.Replace || code == Opcode.Slice || code == Opcode.Clamp)
        {
            value = Span(code, Take(stack, ref top, step.Arg));
            return true;
        }

        value = null;
        return false;
    }

    private static JsonValue TextCall(Opcode code, JsonNode? operand) =>
        TryText(operand, out var text)
            ? code == Opcode.Length
                ? JsonValue.Create(text.Length)
                : JsonValue.Create(Mapped(code, text)) ?? throw new FormatException($"{code.Name} needs text.")
            : throw new FormatException($"{code.Name} needs text.");

    private static string Mapped(Opcode code, string text)
    {
        return code == Opcode.ToLower ? text.ToLowerInvariant()
            : code == Opcode.ToUpper ? text.ToUpperInvariant()
            : code == Opcode.Trim ? text.Trim()
            : throw new InvalidOperationException($"No evaluator is registered for '{code.Name}'.");
    }

    private static JsonValue NumberCall(Opcode code, JsonNode? operand)
    {
        if (!TryNumber(operand, out var number) || !double.IsFinite(number))
        {
            throw new FormatException($"{code.Name} needs numbers.");
        }

        var result = code == Opcode.Abs ? Math.Abs(number) : Math.Round(number, MidpointRounding.AwayFromZero);
        return JsonValue.Create(result);
    }

    private static JsonNode? Edge(string name, JsonNode? items, bool first)
    {
        var array = Items(name, items);
        return array.Count == 0
            ? throw new FormatException($"{name} needs an element.")
            : Clone(first ? array[0] : array[^1]);
    }

    private static JsonNode? Clone(JsonNode? value) => value?.DeepClone();

    private static JsonValue Find(JsonNode? items, JsonNode? sought)
    {
        var array = Items("indexOf", items);
        for (var index = 0; index < array.Count; index++)
        {
            if (Same(array[index], sought))
            {
                return JsonValue.Create(index);
            }
        }

        return JsonValue.Create(-1);
    }

    private static JsonNode? Span(Opcode code, JsonNode?[] terms)
    {
        return code == Opcode.Substring ? Cut(terms)
            : code == Opcode.Replace ? Swap(terms)
            : code == Opcode.Slice ? Window(terms)
            : code == Opcode.Clamp ? Bound(terms)
            : throw new InvalidOperationException($"No evaluator is registered for '{code.Name}'.");
    }

    private static JsonValue Cut(JsonNode?[] terms)
    {
        if (!TryText(terms[0], out var text))
        {
            throw new FormatException("substring needs text.");
        }

        if (!Whole(terms[1], out var start))
        {
            throw new FormatException("substring needs a whole number.");
        }

        var count = terms.Length == 3 ? Piece(terms[2]) : text.Length - start;
        return start > text.Length || count < 0 || (long)start + count > text.Length
            ? throw new FormatException("substring is outside the text.")
            : JsonValue.Create(text.Substring(start, count)) ?? throw new FormatException("substring needs text.");
    }

    private static int Piece(JsonNode? node)
    {
        return Whole(node, out var count)
            ? count
            : throw new FormatException("substring needs a whole number.");
    }

    private static JsonValue Swap(JsonNode?[] terms) =>
        !TryText(terms[0], out var text) || !TryText(terms[1], out var part) || !TryText(terms[2], out var next)
            ? throw new FormatException("replace needs text.")
            : part.Length == 0
                ? throw new FormatException("replace needs a part.")
                : JsonValue.Create(text.Replace(part, next, StringComparison.Ordinal))
                    ?? throw new FormatException("replace needs text.");

    private static JsonArray Window(JsonNode?[] terms)
    {
        var array = Items("slice", terms[0]);
        if (!Whole(terms[1], out var start))
        {
            throw new FormatException("slice needs a whole number.");
        }

        var count = terms.Length == 3 ? Taken(terms[2]) : start >= array.Count ? 0 : array.Count - start;
        if (start >= array.Count || count == 0)
        {
            return [];
        }

        var result = new JsonArray();
        var end = Math.Min(array.Count, start + count);
        for (var index = start; index < end; index++)
        {
            Copy(result, array[index]);
        }

        return result;
    }

    private static int Taken(JsonNode? node) =>
        !Whole(node, out var count)
            ? throw new FormatException("slice needs a whole number.")
            : count <= Limit
                ? count
                : throw new FormatException($"slice accepts at most {Limit} elements.");

    private static JsonValue Bound(JsonNode?[] terms)
    {
        if (!Finite(terms[0], out var number) || !Finite(terms[1], out var low) || !Finite(terms[2], out var high))
        {
            throw new FormatException("clamp needs numbers.");
        }

        if (low > high)
        {
            throw new FormatException("clamp needs a range.");
        }

        var bounded = number < low ? low : number > high ? high : number;
        return JsonValue.Create(bounded);
    }

    private static bool Finite(JsonNode? node, out double value) =>
        TryNumber(node, out value) && double.IsFinite(value);

    private static bool Whole(JsonNode? node, out int value)
    {
        value = 0;
        if (!TryNumber(node, out var number)
            || !double.IsFinite(number)
            || number != Math.Truncate(number)
            || number < 0
            || number > int.MaxValue)
        {
            return false;
        }

        value = (int)number;
        return true;
    }
}
