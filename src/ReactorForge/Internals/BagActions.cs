using System.Text.Json.Nodes;

namespace ReactorForge.Internals;

/// <summary>
/// Writes a set, toggle, or increment into the screen state.
/// </summary>
internal static class BagActions
{
    internal static void Run(Document.Command command, JsonNode? scope, ScreenState state)
    {
        switch (command)
        {
            case Store store:
                Write(store, scope, state);
                break;
            case Toggle toggle:
                state.Write(toggle.StateKey, JsonValue.Create(!Flag(toggle.StateKey, state.Read(toggle.StateKey))));
                break;
            case Increment increment:
                state.Write(increment.StateKey, JsonValue.Create(Number(increment.StateKey, state.Read(increment.StateKey)) + increment.Step));
                break;
            default:
                throw new InvalidOperationException("Only a set, toggle, or increment updates screen state.");
        }
    }

    private static void Write(Store store, JsonNode? scope, ScreenState state)
    {
        for (var index = 0; index < store.Assignments.Count; index++)
        {
            var assignment = store.Assignments[index];
            var formula = assignment.Formula ?? Formula.Lower(assignment.Value);
            state.Write(assignment.StateKey, Evaluation.Run(formula, scope, state));
        }
    }

    private static bool Flag(string key, JsonNode? value)
    {
        return value is null
            ? false
            : value is JsonValue json && json.TryGetValue<bool>(out var flag)
                ? flag
                : throw new FormatException($"'{key}' is not a bool.");
    }

    private static double Number(string key, JsonNode? value)
    {
        return value is null
            ? 0
            : value is JsonValue json && json.TryGetValue<double>(out var number)
                ? number
                : throw new FormatException($"'{key}' is not a number.");
    }
}
