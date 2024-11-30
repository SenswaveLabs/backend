using SignalRSwaggerGen.Attributes;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.Api.Hubs;

[SignalRHub]
public interface ILiveUpdatesHub
{
    Task Initialized();
    Task FailedToInitialize(string reason);
    Task Update(string updateType, JsonNode data);
}
