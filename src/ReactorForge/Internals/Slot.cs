namespace ReactorForge.Internals;

/// <summary>
/// One property the document set. The index selects a typed buffer, or a formula when <see cref="Expression"/> is set.
/// </summary>
internal readonly record struct Slot(ushort Id, ValueKind Kind, ushort Token, int Index, bool Expression);
