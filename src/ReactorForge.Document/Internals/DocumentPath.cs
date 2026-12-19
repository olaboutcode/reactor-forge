using System.Runtime.ExceptionServices;
using System.Text.Json;

namespace ReactorForge.Document.Internals;

/// <summary>
/// The node a JSON reader is inside. Reading is synchronous, so the path is thread-static.
/// </summary>
internal static class DocumentPath
{
    [ThreadStatic]
    private static Stack<string>? segments;

    internal static T Read<T>(string segment, Func<T> read)
    {
        T value = default!;
        Read(segment, () =>
        {
            value = read();
        });
        return value;
    }

    internal static void Read(string segment, System.Action load)
    {
        using (Enter(segment))
        {
            try
            {
                load();
            }
            catch (JsonException error)
            {
                Rethrow(error);
            }
            catch (FormatException error)
            {
                Rethrow(error);
            }
        }
    }

    internal static Exception Fail(string segment, Exception error)
    {
        using (Enter(segment))
        {
            return Prefixed(error);
        }
    }

    private static Scope Enter(string segment)
    {
        var stack = segments ??= new Stack<string>();
        stack.Push(segment);
        return new Scope(stack);
    }

    private static void Rethrow(Exception error)
    {
        // An inner scope already named the node. Adding this scope again would write the path twice.
        if (AlreadyPrefixed(error.Message))
        {
            ExceptionDispatchInfo.Capture(error).Throw();
        }

        throw Prefixed(error);
    }

    private static Exception Prefixed(Exception error)
    {
        var message = $"{Current()}: {error.Message}";
        return error is JsonException
            ? new JsonException(message, error)
            : new FormatException(message, error);
    }

    private static bool AlreadyPrefixed(string message)
    {
        var split = message.IndexOf(": ", StringComparison.Ordinal);
        return split > 0 && !message.AsSpan(0, split).Contains(' ');
    }

    private static string Current()
    {
        if (segments is not { Count: > 0 } stack)
        {
            return "";
        }

        var parts = stack.ToArray();
        Array.Reverse(parts);
        return string.Join('.', parts);
    }

    private sealed class Scope(Stack<string> stack) : IDisposable
    {
        public void Dispose() => stack.Pop();
    }
}
