using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Turns a tap into a screen change or a return.
/// The app owns the shell and the back stack. A popup action is not invoked.
/// </summary>
internal static class Navigation
{
    static System.Action<string, JsonNode?, ScreenState>? navigate;

    static System.Action<JsonNode?, ScreenState>? back;

    internal static void SetNavigate(System.Action<string, JsonNode?, ScreenState> handler) => navigate = handler;

    internal static void SetBack(System.Action<JsonNode?, ScreenState> handler) => back = handler;

    internal static void Clear()
    {
        navigate = null;
        back = null;
    }

    internal static void Listen(VisualNode visual, IReadOnlyList<ReactorForge.DSL.Action> actions, JsonNode scope, ScreenState state)
    {
        if (visual is not MauiReactor.IView view || !HasTap(actions))
        {
            return;
        }

        view.OnTapped(() => Run(actions, scope, state));
    }

    private static bool HasTap(IReadOnlyList<ReactorForge.DSL.Action> actions)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            if (IsTap(actions[index]))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsTap(ReactorForge.DSL.Action action)
    {
        return action.Command is Navigate or Back
            && (string.IsNullOrEmpty(action.Source)
                || string.Equals(action.Source, "tap", StringComparison.Ordinal));
    }

    private static void Run(IReadOnlyList<ReactorForge.DSL.Action> actions, JsonNode item, ScreenState state)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            var action = actions[index];
            if (!IsTap(action))
            {
                continue;
            }

            switch (action.Command)
            {
                case Navigate command:
                    Open(command.Screen, item, state);
                    break;
                case Back:
                    Pop(item, state);
                    break;
                default:
                    break;
            }
        }
    }

    private static void Open(string screen, JsonNode item, ScreenState state)
    {
        if (navigate is null)
        {
            throw new InvalidOperationException("No navigator is registered.");
        }

        navigate(screen, item, state);
    }

    private static void Pop(JsonNode item, ScreenState state)
    {
        if (back is null)
        {
            throw new InvalidOperationException("No back handler is registered.");
        }

        back(item, state);
    }
}
