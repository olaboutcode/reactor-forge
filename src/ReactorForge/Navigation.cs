using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge;

/// <summary>
/// Turns a tap into one intent for the host: open a url, show a screen, or go back.
/// A popup action is not invoked.
/// </summary>
internal static class Navigation
{
    /// <summary>The document address and the handler that belongs to the render that built the tree.</summary>
    internal readonly record struct Link(string? DocumentUrl, Action<ForgeTap>? OnTap);

    internal static void Listen(
        VisualNode visual,
        IReadOnlyList<DSL.Action> actions,
        JsonNode scope,
        ScreenState state,
        Link link)
    {
        if (visual is not MauiReactor.IView view || !HasTap(actions))
        {
            return;
        }

        // A button keeps the touch, so a gesture recognizer on it never runs.
        if (visual is MauiReactor.Button button)
        {
            button.OnClicked(() => Run(actions, scope, state, link));
            return;
        }

        view.OnTapped(() => Run(actions, scope, state, link));
    }

    private static bool HasTap(IReadOnlyList<DSL.Action> actions)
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

    private static bool IsTap(DSL.Action action)
    {
        return action.Command is Navigate or Back
            && (string.IsNullOrEmpty(action.Source)
                || string.Equals(action.Source, "tap", StringComparison.Ordinal));
    }

    private static void Run(
        IReadOnlyList<DSL.Action> actions,
        JsonNode item,
        ScreenState state,
        Link link)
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
                    Dispatch(command, item, state, link);
                    break;
                case Back:
                    Report(new GoBack(item, state), link);
                    break;
                default:
                    break;
            }
        }
    }

    private static void Dispatch(Navigate command, JsonNode item, ScreenState state, Link link)
    {
        var hasUrl = command.Url is not null || command.Formula is not null;
        var hasScreen = !string.IsNullOrEmpty(command.Screen);
        if (hasUrl == hasScreen)
        {
            throw new InvalidOperationException(hasUrl ? "An action has one command." : "navigate needs a screen.");
        }

        if (hasUrl)
        {
            Follow(command, item, state, link);
            return;
        }

        Report(new ShowScreen(command.Screen!, item, state, command.Presentation), link);
    }

    private static void Follow(Navigate command, JsonNode item, ScreenState state, Link link)
    {
        var resolved = Resolve(Address(command, item, state), link.DocumentUrl);
        Report(new OpenUrl(resolved, item, state, command.Presentation), link);
    }

    private static void Report(ForgeTap tap, Link link)
    {
        var handler = link.OnTap ?? throw new InvalidOperationException("No navigator is registered.");
        handler(tap);
    }

    private static string Address(Navigate command, JsonNode item, ScreenState state)
    {
        var formula = (command.Formula ?? (command.Url is { } url ? Formula.Lower(url) : null))
            ?? throw new FormatException("A navigate url must be a string.");

        var value = Evaluation.Run(formula, item, state);
        return value is JsonValue json
            && json.TryGetValue<string>(out var text)
            && !string.IsNullOrWhiteSpace(text)
            ? text
            : throw new FormatException("A navigate url must be a string.");
    }

    private static string Resolve(string address, string? documentUrl)
    {
        return Uri.TryCreate(address, UriKind.Absolute, out var absolute)
            ? absolute.AbsoluteUri
            : documentUrl is not null && Uri.TryCreate(documentUrl, UriKind.Absolute, out var basis)
                ? new Uri(basis, address).AbsoluteUri
                : throw new FormatException("A relative url needs the current document address.");
    }
}
