using System.Text.Json.Nodes;
using MauiReactor;

namespace ReactorForge.Internals;

/// <summary>
/// Turns a tap into one host ask: open a url, show a page, go back, name a popup, or name a call.
/// A popup is reported and is not opened. A named intent is reported and is not performed.
/// </summary>
internal static class Navigation
{
    /// <summary>
    /// The document address and the handlers that belong to the render that built the tree.
    /// </summary>
    internal readonly record struct Link(
        string? DocumentUrl,
        Action<ForgeNavigation>? OnNavigation,
        Action<ForgeIntent>? OnIntent);

    internal static void Listen(
        VisualNode visual,
        IReadOnlyList<Document.Action> actions,
        ScopeHold hold,
        Link link)
    {
        if (visual is not MauiReactor.IView view || !HasHost(actions))
        {
            return;
        }

        // A button and an image button keep the touch, so a gesture recognizer on either never runs.
        if (visual is MauiReactor.Button button)
        {
            button.OnClicked(() => Run(actions, hold, link));
            return;
        }

        if (visual is MauiReactor.ImageButton imageButton)
        {
            imageButton.OnClicked(() => Run(actions, hold, link));
            return;
        }

        view.OnTapped(() => Run(actions, hold, link));
    }

    private static bool HasHost(IReadOnlyList<Document.Action> actions)
    {
        for (var index = 0; index < actions.Count; index++)
        {
            if (IsNavigation(actions[index]) || IsIntent(actions[index]))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsNavigation(Document.Action action)
    {
        return action.Command is Navigate or Back
            && (string.IsNullOrEmpty(action.Source)
                || string.Equals(action.Source, "tap", StringComparison.Ordinal));
    }

    private static bool IsIntent(Document.Action action)
    {
        return action.Command is Popup or Intent
            && (string.IsNullOrEmpty(action.Source)
                || string.Equals(action.Source, "tap", StringComparison.Ordinal));
    }

    private static void Run(
        IReadOnlyList<Document.Action> actions,
        ScopeHold hold,
        Link link)
    {
        var item = hold.Node ?? throw new InvalidOperationException("A tap has no row.");
        var state = hold.State ?? throw new InvalidOperationException("A tap has no screen state.");
        for (var index = 0; index < actions.Count; index++)
        {
            var action = actions[index];
            switch (action.Command)
            {
                case Navigate command when IsNavigation(action):
                    Dispatch(command, item, state, link);
                    break;
                case Back when IsNavigation(action):
                    Report(new GoBack(item, state), link);
                    break;
                case Popup command when IsIntent(action):
                    Report(new ShowPopup(command.Name, item, state), link);
                    break;
                case Intent command when IsIntent(action):
                    Report(new NamedIntent(command.Name, Value(command, item, state), item, state), link);
                    break;
                default:
                    break;
            }
        }
    }

    private static void Dispatch(Navigate command, JsonNode item, ScreenState state, Link link)
    {
        var hasUrl = command.Url is not null || command.Formula is not null;
        var hasPage = !string.IsNullOrEmpty(command.Page);
        if (hasUrl == hasPage)
        {
            throw new InvalidOperationException(hasUrl ? "An action has one command." : "navigate needs a page.");
        }

        if (hasUrl)
        {
            Follow(command, item, state, link);
            return;
        }

        Report(new ShowPage(command.Page!, item, state, Host(command.Presentation)), link);
    }

    private static void Follow(Navigate command, JsonNode item, ScreenState state, Link link)
    {
        var resolved = Resolve(Address(command, item, state), link.DocumentUrl);
        Report(new OpenUrl(resolved, item, state, Host(command.Presentation)), link);
    }

    private static Presentation? Host(Document.Presentation? presentation)
    {
        return presentation switch
        {
            null => null,
            Document.Presentation.Push => Presentation.Push,
            Document.Presentation.Sheet => Presentation.Sheet,
            _ => throw new InvalidOperationException($"'{presentation}' is not a presentation."),
        };
    }

    private static void Report(ForgeNavigation navigation, Link link)
    {
        var handler = link.OnNavigation ?? throw new InvalidOperationException("No navigator is registered.");
        handler(navigation);
    }

    private static void Report(ForgeIntent intent, Link link)
    {
        var handler = link.OnIntent ?? throw new InvalidOperationException("No intent handler is registered.");
        handler(intent);
    }

    private static JsonNode? Value(Intent command, JsonNode item, ScreenState state)
    {
        var formula = command.Formula ?? (command.Value is { } value ? Formula.Lower(value) : null);
        return formula is null ? null : Evaluation.Run(formula, item, state);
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
