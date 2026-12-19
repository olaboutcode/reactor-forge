using System.Text.Json.Nodes;
using ReactorForge;

namespace ClientApp.Components.Forms;

/// <summary>
/// Forwards a submit to every example on the page. Forge keeps one handler.
/// </summary>
internal static class FormRelay
{
    private static readonly List<Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState>> Handlers = [];

    internal static void Listen(Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        if (!Handlers.Contains(handler))
        {
            Handlers.Add(handler);
        }

        Forge.Submit(Dispatch);
    }

    internal static void Ignore(Action<string, IReadOnlyDictionary<string, JsonNode?>, JsonNode?, ScreenState> handler)
    {
        Handlers.Remove(handler);
        Forge.Submit(Handlers.Count == 0 ? static (_, _, _, _) => { } : Dispatch);
    }

    private static void Dispatch(
        string form,
        IReadOnlyDictionary<string, JsonNode?> fields,
        JsonNode? row,
        ScreenState state)
    {
        foreach (var handler in Handlers)
        {
            handler(form, fields, row, state);
        }
    }
}
