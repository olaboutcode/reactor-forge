#pragma warning disable MA0048 // Cases of one union share this file.

using ReactorForge.Document.Internals;

namespace ReactorForge.Document;

/// <summary>
/// What an action does.
/// </summary>
public readonly union Command(Navigate, Popup, Intent, Store, Submit, Back, Toggle, Increment);

/// <summary>
/// Opens a screen in this document, or loads the document at <see cref="Url"/>. 
/// <see cref="Presentation"/> is <see cref="ReactorForge.Document.Presentation"/> when the action names one.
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
/// Names a call the app performs. The view does not perform it.
/// </summary>
/// <param name="Name">The call name from the document.</param>
/// <param name="Value">The value to evaluate, when the action has one.</param>
public sealed record class Intent(string Name, Expr? Value = null)
{
    /// <summary>
    /// <see cref="Value"/> lowered to postfix opcodes.
    /// </summary>
    internal Formula? Formula { get; init; }
}

/// <summary>
/// One state key written into the screen state.
/// </summary>
public sealed record class Assignment(string StateKey, Expr Value)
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

/// <summary>
/// Flips a bool in the screen state. A missing state key starts at false.
/// </summary>
public sealed record class Toggle(string StateKey);

/// <summary>
/// Adds <see cref="Step"/> to a number in the screen state. A missing state key starts at 0.
/// </summary>
public sealed record class Increment(string StateKey, double Step);
