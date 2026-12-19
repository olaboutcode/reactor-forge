namespace ReactorForge.Document.Internals;

/// <summary>
/// One postfix step. <see cref="Arg"/> indexes a path, a literal, or a term count.
/// </summary>
internal readonly record struct Instruction(Opcode Code, int Arg);
