namespace ReactorForge.Document.Internals;

/// <summary>
/// One postfix step. <see cref="Arg"/> indexes a path, a literal, a term count, or a nested formula.
/// </summary>
internal readonly record struct Instruction(Opcode Code, int Arg);
