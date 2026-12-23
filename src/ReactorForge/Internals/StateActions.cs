using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Runs a set action on tap. It writes the screen state and asks the mounted component to render again.
/// </summary>
internal static class StateActions
{
    internal static void Listen(
        VisualNode visual,
        IReadOnlyList<Document.Action> actions,
        JsonNode scope,
        ScreenState state)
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
                Run(actions, scope, state, button);
            });
            return;
        }

        if (visual is MauiReactor.ImageButton imageButton)
        {
            var previous = ((MauiReactor.IImageButton)imageButton).ClickedEvent;
            imageButton.OnClicked(() =>
            {
                previous?.Execute(null, EventArgs.Empty);
                Run(actions, scope, state, imageButton);
            });
            return;
        }

        view.OnTapped(() => Run(actions, scope, state, visual));
    }

    private static bool HasSet(IReadOnlyList<Document.Action> actions)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            if (IsSet(actions[index]))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsSet(Document.Action action)
    {
        return action.Command is Store
            && (string.IsNullOrEmpty(action.Source)
                || string.Equals(action.Source, "tap", StringComparison.Ordinal));
    }

    private static void Run(
        IReadOnlyList<Document.Action> actions,
        JsonNode scope,
        ScreenState state,
        VisualNode visual)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            var action = actions[index];
            if (IsSet(action) && action.Command is Store store)
            {
                Write(store, scope, state);
            }
        }

        var container = ((IVisualNode)visual).GetContainerComponent();
        if (container is ForgeView view)
        {
            view.NoteLiteral();
        }

        container?.InvalidateComponent();
    }

    private static void Write(Store store, JsonNode scope, ScreenState state)
    {
        for (var index = 0; index < store.Assignments.Count; index++)
        {
            var assignment = store.Assignments[index];
            var formula = assignment.Formula ?? Formula.Lower(assignment.Value);
            state.Write(assignment.Key, Evaluation.Run(formula, scope, state));
        }
    }
}
