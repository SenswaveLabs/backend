using System.Text.Json;

namespace Senswave.LiveUpdates.Api.Events;

/// <summary>
/// JSON settings shared by every SignalR live event (camelCase web defaults).
/// </summary>
public static class LiveEventSerialization
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
