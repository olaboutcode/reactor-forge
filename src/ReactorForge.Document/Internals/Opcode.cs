namespace ReactorForge.Document.Internals;

/// <summary>
/// One formula opcode. <see cref="Name"/> is the JSON key.
/// </summary>
internal sealed record class Opcode(string Name)
{
    public static Opcode Path { get; } = new("path");

    public static Opcode Lit { get; } = new("lit");

    public static Opcode Eq { get; } = new("eq");

    public static Opcode Ne { get; } = new("ne");

    public static Opcode Lt { get; } = new("lt");

    public static Opcode Gt { get; } = new("gt");

    public static Opcode And { get; } = new("and");

    public static Opcode Or { get; } = new("or");

    public static Opcode Not { get; } = new("not");

    public static Opcode Add { get; } = new("add");

    public static Opcode Sub { get; } = new("sub");

    public static Opcode Mul { get; } = new("mul");

    public static Opcode Div { get; } = new("div");

    public static Opcode Concat { get; } = new("concat");

    public static Opcode If { get; } = new("if");

    public static Opcode Coalesce { get; } = new("coalesce");

    public static Opcode Format { get; } = new("format");

    public static Opcode Token { get; } = new("token");

    public static Opcode Filter { get; } = new("filter");

    public static Opcode Map { get; } = new("map");

    public static Opcode Count { get; } = new("count");

    public static Opcode Sum { get; } = new("sum");

    public static Opcode Min { get; } = new("min");

    public static Opcode Max { get; } = new("max");

    public static Opcode Contains { get; } = new("contains");

    public static Opcode StartsWith { get; } = new("startsWith");

    public static Opcode EndsWith { get; } = new("endsWith");

    public static Opcode ToLower { get; } = new("toLower");

    public static Opcode ToUpper { get; } = new("toUpper");

    public static Opcode Trim { get; } = new("trim");

    public static Opcode Substring { get; } = new("substring");

    public static Opcode Replace { get; } = new("replace");

    public static Opcode Length { get; } = new("length");

    public static Opcode First { get; } = new("first");

    public static Opcode Last { get; } = new("last");

    public static Opcode Slice { get; } = new("slice");

    public static Opcode IndexOf { get; } = new("indexOf");

    public static Opcode Abs { get; } = new("abs");

    public static Opcode Round { get; } = new("round");

    public static Opcode Clamp { get; } = new("clamp");

    internal static IReadOnlyList<Opcode> Known { get; } =
    [
        Path,
        Lit,
        Eq,
        Ne,
        Lt,
        Gt,
        And,
        Or,
        Not,
        Add,
        Sub,
        Mul,
        Div,
        Concat,
        If,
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
        Clamp,
    ];
}
