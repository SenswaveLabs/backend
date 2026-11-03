namespace Senswave.LiveUpdates.Api.Events.Devices;

/// <summary>Sent as <c>homeAccessRevoked</c>.</summary>
public sealed record HomeAccessRevokedLiveEvent(Guid HomeId);
