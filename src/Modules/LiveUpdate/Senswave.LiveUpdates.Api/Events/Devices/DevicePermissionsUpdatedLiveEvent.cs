namespace Senswave.LiveUpdates.Api.Events.Devices;

/// <summary>Sent as <c>devicePermissionsUpdate</c>.</summary>
public sealed record DevicePermissionsUpdatedLiveEvent(Guid EventId, Guid DeviceId, DateTime OccurredAtUtc);
