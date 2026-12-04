namespace ReactorForge.DSL;

/// <summary>
/// A path into the data object flowing down from the parent, such as <c>prayer.title</c>.
/// </summary>
public sealed record Binding(string Expression);
