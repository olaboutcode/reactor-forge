using MauiReactor;
using DocumentMotion = ReactorForge.Motion.DSL.Motion;

namespace ReactorForge.Motion;

/// <summary>
/// The recipes on one node. Each one is a Reactor.Motion recipe bound to a view.
/// </summary>
internal sealed class Premiere
{
    readonly Cue[] _cues;

    internal Premiere(IReadOnlyList<DocumentMotion> motions)
    {
        _cues = new Cue[motions.Count];
        for (var index = 0; index < motions.Count; index++)
        {
            _cues[index] = new Cue(motions[index]);
        }
    }

    internal VisualNode Bind(VisualNode visual, string? id, bool self)
    {
        foreach (var cue in _cues)
        {
            if (cue.Bound || !Matches(cue, id, self))
            {
                continue;
            }

            var captured = cue;
            visual = Reactor.Motion.VisualNodeExtensions.BindMotion(
                visual,
                Recipe.Build(captured.Motion),
                player => Players.Remember(captured.Motion.Id, player));
            captured.Bound = true;
        }

        return visual;
    }

    internal void Seen(string? id)
    {
        foreach (var cue in _cues)
        {
            if (cue.Bound || !Matches(cue, id, self: false))
            {
                continue;
            }

            cue.Bound = true;
        }
    }

    internal void RequireBound()
    {
        foreach (var cue in _cues)
        {
            if (cue.Bound)
            {
                continue;
            }

            throw new InvalidOperationException(
                string.IsNullOrEmpty(cue.Motion.Target)
                    ? "A motion was not played."
                    : $"No child is named '{cue.Motion.Target}'.");
        }
    }

    private static bool Matches(Cue cue, string? id, bool self) =>
        self
            ? string.IsNullOrEmpty(cue.Motion.Target)
            : !string.IsNullOrEmpty(cue.Motion.Target) && string.Equals(cue.Motion.Target, id, StringComparison.Ordinal);

    private sealed class Cue(DocumentMotion motion)
    {
        internal DocumentMotion Motion { get; } = motion;

        internal bool Bound { get; set; }
    }
}
