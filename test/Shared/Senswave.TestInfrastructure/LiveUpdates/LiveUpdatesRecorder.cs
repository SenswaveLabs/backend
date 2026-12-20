using Microsoft.AspNetCore.SignalR.Client;
using Senswave.TestInfrastructure.Helpers;
using System.Text.Json.Nodes;

namespace Senswave.TestInfrastructure.LiveUpdates;

/// <summary>
/// Records every SignalR "Update" message a connection receives so end tests can
/// wait for a specific live event or assert that one never arrived.
/// </summary>
public sealed class LiveUpdatesRecorder
{
    private static readonly string[] RoutingMetadata = ["targetUserIds", "ownerId", "userId", "actorUserId"];

    private readonly List<(string Type, JsonObject Payload)> _updates = [];
    private readonly Lock _lock = new();

    private LiveUpdatesRecorder() { }

    public static LiveUpdatesRecorder Attach(HubConnection connection)
    {
        var recorder = new LiveUpdatesRecorder();
        connection.On<string, JsonObject>("Update", (type, payload) =>
        {
            lock (recorder._lock)
                recorder._updates.Add((type, payload));
        });
        return recorder;
    }

    public async Task<JsonObject> WaitFor(string type, Func<JsonObject, bool>? match = null, int timeoutSeconds = 10)
    {
        try
        {
            return await Wait.For(_ => Task.FromResult(Find(type, match)), $"live event '{type}'", TimeSpan.FromSeconds(timeoutSeconds));
        }
        catch (Xunit.Sdk.XunitException)
        {
            string received;
            lock (_lock)
                received = string.Join(", ", _updates.Select(u => u.Type));
            throw new Xunit.Sdk.XunitException($"Live event '{type}' was not received within {timeoutSeconds}s. Received: [{received}]");
        }
    }

    public int Count(string type)
    {
        lock (_lock)
            return _updates.Count(u => u.Type == type);
    }

    public async Task AssertNotReceived(string type, Func<JsonObject, bool>? match = null, int waitMilliseconds = 1500)
    {
        await Task.Delay(waitMilliseconds);
        Assert.Null(Find(type, match));
    }

    public async Task AssertNothingReceived(Func<JsonObject, bool> match, int waitMilliseconds = 1500)
    {
        await Task.Delay(waitMilliseconds);
        lock (_lock)
            Assert.DoesNotContain(_updates, u => match(u.Payload));
    }

    public void Clear()
    {
        lock (_lock)
            _updates.Clear();
    }

    public static void AssertHasNoRoutingMetadata(JsonObject payload)
    {
        foreach (var name in RoutingMetadata)
            Assert.False(payload.ContainsKey(name), $"Live event payload must not contain routing metadata '{name}'.");
    }

    private JsonObject? Find(string type, Func<JsonObject, bool>? match)
    {
        lock (_lock)
            return _updates.FirstOrDefault(u => u.Type == type && (match is null || match(u.Payload))).Payload;
    }
}

public static class LiveEventPayloadExtensions
{
    public static bool Has(this JsonObject payload, string property, Guid value)
        => string.Equals(payload[property]?.ToString(), value.ToString(), StringComparison.OrdinalIgnoreCase);

    public static bool Has(this JsonObject payload, string property, string value)
        => string.Equals(payload[property]?.ToString(), value, StringComparison.Ordinal);
}
