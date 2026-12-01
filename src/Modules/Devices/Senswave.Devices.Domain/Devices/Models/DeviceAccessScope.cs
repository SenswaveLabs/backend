namespace Senswave.Devices.Domain.Devices.Models;

/// <summary>
/// The data needed to resolve a user's access to a device without extra lookups:
/// the device, the owner of its home and the user's access to that home.
/// </summary>
public sealed record DeviceAccessScope(Guid DeviceId, Guid HomeOwnerId, AccessLevel HomeAccess);
