using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Runs a set, toggle, or increment on tap. It writes the screen state and asks the mounted component to render again.
/// </summary>
internal static class StateActions
{
    internal static void Listen(
        VisualNode visual,
        IReadOnlyList<Document.Action> actions,
        ScopeHold hold)
    {
        if (visual is not MauiReactor.IView view || !HasSet(actions))
        {
            return;
        }

        if (visual is MauiReactor.Button button)
        {
            var previous = ((MauiReactor.IButton)button).ClickedEvent;
            button.OnClicked(() =>
            {
                previous?.Execute(null, EventArgs.Empty);
                Run(actions, hold, button);
            });
            return;
        }

        if (visual is MauiReactor.ImageButton imageButton)
        {
            var previous = ((MauiReactor.IImageButton)imageButton).ClickedEvent;
            imageButton.OnClicked(() =>
            {
                previous?.Execute(null, EventArgs.Empty);
                Run(actions, hold, imageButton);
            });
            return;
        }

        view.OnTapped(() => Run(actions, hold, visual));
    }

    private static bool HasSet(IReadOnlyList<Document.Action> actions)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            if (IsBag(actions[index]))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsBag(Document.Action action)
    {
        return action.Command is Store or Toggle or Increment
            && (string.IsNullOrEmpty(action.Source)
                || string.Equals(action.Source, "tap", StringComparison.Ordinal));
    }

    private static void Run(
        IReadOnlyList<Document.Action> actions,
        ScopeHold hold,
        VisualNode visual)
    {
        var scope = hold.Node ?? throw new InvalidOperationException("A tap has no row.");
        var state = hold.State ?? throw new InvalidOperationException("A tap has no screen state.");
        var container = ((IVisualNode)visual).GetContainerComponent();
        for (var index = 0; index < actions.Count; index++)
        {
            var action = actions[index];
            if (IsBag(action))
            {
                state.Scope = scope;
                BagActions.Run(action.Command, scope, state);
                Note(action.Command, container as ForgeView);
            }
        }

        container?.InvalidateComponent();
    }

    private static void Note(Document.Command command, ForgeView? view)
    {
        switch (command)
        {
            case Store store:
                for (var index = 0; index < store.Assignments.Count; index++)
                {
                    view?.NoteLiteral(store.Assignments[index].StateKey);
                }

                break;
            case Toggle toggle:
                view?.NoteLiteral(toggle.StateKey);
                break;
            case Increment increment:
                view?.NoteLiteral(increment.StateKey);
                break;
            default:
                break;
        }
    }
}
