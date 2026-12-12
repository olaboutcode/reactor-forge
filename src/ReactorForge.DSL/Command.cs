#pragma warning disable MA0048 // Cases of one union share this file.

using ReactorForge.DSL.Internals;

namespace ReactorForge.DSL;

/// <summary>
/// What an action does.
/// </summary>
public readonly union Command(Navigate, Popup, Store, Submit, Back);

/// <summary>
/// Opens a screen in this document, or loads the document at <see cref="Url"/>. 
/// <see cref="Presentation"/> is <see cref="ReactorForge.DSL.Presentation"/> when the action names one.
/// </summary>
public sealed record class Navigate(string? Page = null, Expr? Url = null, Presentation? Presentation = null)
{
    /// <summary>
    /// <see cref="Url"/> lowered to postfix opcodes.
    /// </summary>
    internal Formula? Formula { get; init; }
}

/// <summary>
/// Opens a popup.
/// </summary>
public sealed record class Popup(string Name);

/// <summary>
/// One key written into the screen state.
/// </summary>
public sealed record class Assignment(string Key, Expr Value)
{
    /// <summary>
    /// <see cref="Value"/> lowered to postfix opcodes. <see cref="Formula.StateReads"/> lists the state keys it reads.
    /// </summary>
    internal Formula? Formula { get; init; }
}

/// <summary>
/// Writes literals into the screen state.
/// </summary>
public sealed record class Store(IReadOnlyList<Assignment> Assignments);

/// <summary>
/// Submits a form.
/// </summary>
public sealed record class Submit(string Form, IReadOnlyList<string>? Fields);

/// <summary>
/// Goes back. The document does not name a screen.
/// </summary>
public sealed record class Back;
