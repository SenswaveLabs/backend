namespace Senswave.LiveUpdates.Api.Events.Devices;

/// <summary>Sent as <c>devicesTopologyUpdate</c>.</summary>
public sealed record DevicesTopologyUpdatedLiveEvent(Guid EventId, Guid HomeId, Guid DeviceId, string Change, DateTime OccurredAtUtc)
{
    public DevicesTopologyUpdatedLiveEvent(Guid homeId) : this(Guid.Empty, homeId, Guid.Empty, string.Empty, default) { }
}
