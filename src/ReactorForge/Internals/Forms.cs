using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Sends a form snapshot when a button or an image button is clicked, or an entry is completed.
/// The values are screen state. The app performs the submit.
/// </summary>
internal static class Forms
{
    static readonly ConditionalWeakTable<VisualNode, List<IReadOnlyList<ReactorForge.Document.Action>>> Bindings = [];

    static System.Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState>? handler;

    internal static void Set(System.Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState> next) =>
        handler = next;

    internal static void Clear() => handler = null;

    internal static void Listen(
        VisualNode visual,
        IReadOnlyList<ReactorForge.Document.Action> actions,
        JsonNode? item,
        ScreenState state,
        IReadOnlyList<string> inputs)
    {
        if (!HasSubmit(actions) || visual is not (MauiReactor.Button or MauiReactor.ImageButton or MauiReactor.Entry))
        {
            return;
        }

        if (!Bindings.TryGetValue(visual, out var pending))
        {
            pending = [];
            Bindings.Add(visual, pending);
            Arm(visual, pending, item, state, inputs);
        }

        pending.Add(actions);
    }

    private static bool HasSubmit(IReadOnlyList<ReactorForge.Document.Action> actions)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            if (IsSubmit(actions[index]))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsSubmit(ReactorForge.Document.Action action)
    {
        return action.Command is Submit
            && string.Equals(action.Source, "submit", StringComparison.Ordinal);
    }

    private static void Arm(
        VisualNode visual,
        List<IReadOnlyList<ReactorForge.Document.Action>> pending,
        JsonNode? item,
        ScreenState state,
        IReadOnlyList<string> inputs)
    {
        if (visual is MauiReactor.Button button)
        {
            var previous = ((MauiReactor.IButton)button).ClickedEvent;
            button.OnClicked(() =>
            {
                previous?.Execute(null, EventArgs.Empty);
                Run(pending, item, state, inputs);
            });
            return;
        }

        if (visual is MauiReactor.ImageButton imageButton)
        {
            var previous = ((MauiReactor.IImageButton)imageButton).ClickedEvent;
            imageButton.OnClicked(() =>
            {
                previous?.Execute(null, EventArgs.Empty);
                Run(pending, item, state, inputs);
            });
            return;
        }

        if (visual is MauiReactor.Entry entry)
        {
            entry.OnCompleted(() => Run(pending, item, state, inputs));
        }
    }

    private static void Run(
        List<IReadOnlyList<ReactorForge.Document.Action>> pending,
        JsonNode? item,
        ScreenState state,
        IReadOnlyList<string> inputs)
    {
        for (var index = 0; index < pending.Count; index++)
        {
            var actions = pending[index];
            for (var action = 0; action < actions.Count; action++)
            {
                if (actions[action].Command is Submit command && IsSubmit(actions[action]))
                {
                    Send(command, item, state, inputs);
                }
            }
        }
    }

    private static void Send(Submit command, JsonNode? item, ScreenState state, IReadOnlyList<string> inputs)
    {
        if (handler is null)
        {
            throw new InvalidOperationException("No submit handler is registered.");
        }

        handler(command.Form, Snapshot(command.Fields, state, inputs), item, state);
    }

    private static Dictionary<string, JsonNode?> Snapshot(
        IReadOnlyList<string>? fields,
        ScreenState state,
        IReadOnlyList<string> inputs)
    {
        var keys = fields ?? inputs;
        var snapshot = new Dictionary<string, JsonNode?>(StringComparer.Ordinal);
        for (var index = 0; index < keys.Count; index++)
        {
            var key = keys[index];
            snapshot[key] = state.Holds(key) ? state.Read(key)?.DeepClone() : null;
        }

        return snapshot;
    }
}
