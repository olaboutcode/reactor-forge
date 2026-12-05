namespace ReactorForge.DSL;

/// <summary>One postfix step. <see cref="Arg"/> indexes a path, a literal, or a term count.</summary>
public readonly record struct Instruction(Opcode Code, int Arg);
