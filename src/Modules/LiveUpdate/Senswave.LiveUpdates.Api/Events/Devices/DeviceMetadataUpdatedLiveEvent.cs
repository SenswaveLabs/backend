namespace Senswave.LiveUpdates.Api.Events.Devices;

/// <summary>Sent as <c>deviceMetadataUpdate</c>.</summary>
public sealed record DeviceMetadataUpdatedLiveEvent(Guid EventId, Guid DeviceId, DateTime OccurredAtUtc)
{
    public DeviceMetadataUpdatedLiveEvent(Guid deviceId) : this(Guid.Empty, deviceId, default) { }
}
