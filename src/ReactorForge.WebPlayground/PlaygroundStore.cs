using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Threading.Channels;

namespace ReactorForge.WebPlayground;

/// <summary>
/// Keeps playground documents in memory and tells listeners when one changes.
/// </summary>
internal sealed class PlaygroundStore
{
    private readonly Lock gate = new();
    private readonly Dictionary<string, Entry> entries = [with(StringComparer.Ordinal)];

    internal int Count
    {
        get
        {
            lock (gate)
            {
                return entries.Count;
            }
        }
    }

    internal string Add(JsonNode document, JsonNode? data)
    {
        var entry = Entry.Copy(document, data);
        lock (gate)
        {
            var id = NewId();
            entries.Add(id, entry);
            return id;
        }
    }

    internal bool TryGet(string id, out JsonObject? payload)
    {
        lock (gate)
        {
            if (!entries.TryGetValue(id, out var entry))
            {
                payload = null;
                return false;
            }

            payload = entry.Payload();
            return true;
        }
    }

    internal bool Replace(string id, JsonNode document, JsonNode? data)
    {
        var next = Entry.Copy(document, data);
        Channel<bool>[] listeners;
        lock (gate)
        {
            if (!entries.TryGetValue(id, out var entry))
            {
                return false;
            }

            next.Listeners.AddRange(entry.Listeners);
            entries[id] = next;
            listeners = [.. entry.Listeners];
        }

        Notify(listeners);
        return true;
    }

    internal Subscription? Listen(string id)
    {
        lock (gate)
        {
            if (!entries.TryGetValue(id, out var entry))
            {
                return null;
            }

            var channel = Channel.CreateUnbounded<bool>();
            entry.Listeners.Add(channel);
            return new Subscription(this, id, channel);
        }
    }

    internal void Stop(string id, Channel<bool> channel)
    {
        lock (gate)
        {
            if (entries.TryGetValue(id, out var entry))
            {
                entry.Listeners.Remove(channel);
            }
        }

        channel.Writer.TryComplete();
    }

    private string NewId()
    {
        Span<byte> bytes = stackalloc byte[9];
        string id;
        do
        {
            RandomNumberGenerator.Fill(bytes);
            id = Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }
        while (entries.ContainsKey(id));

        return id;
    }

    private static void Notify(Channel<bool>[] listeners)
    {
        for (var index = 0; index < listeners.Length; index++)
        {
            listeners[index].Writer.TryWrite(true);
        }
    }

    private sealed class Entry
    {
        private Entry(JsonNode document, JsonNode? data)
        {
            Document = document;
            Data = data;
        }

        internal JsonNode Document { get; }

        internal JsonNode? Data { get; }

        internal List<Channel<bool>> Listeners { get; } = [];

        internal static Entry Copy(JsonNode document, JsonNode? data) =>
            new(document.DeepClone(), data?.DeepClone());

        internal JsonObject Payload()
        {
            var payload = new JsonObject
            {
                ["document"] = Document.DeepClone(),
            };
            if (Data is not null)
            {
                payload["data"] = Data.DeepClone();
            }

            return payload;
        }
    }

    internal sealed class Subscription : IDisposable
    {
        private readonly PlaygroundStore store;
        private readonly string id;
        private readonly Channel<bool> channel;

        internal Subscription(PlaygroundStore store, string id, Channel<bool> channel)
        {
            this.store = store;
            this.id = id;
            this.channel = channel;
        }

        internal ChannelReader<bool> Reader => channel.Reader;

        public void Dispose() => store.Stop(id, channel);
    }
}
