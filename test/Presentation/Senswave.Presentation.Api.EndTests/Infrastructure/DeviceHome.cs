namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// A home of the owner with a room and a test broker as its data source, ready for devices.
/// </summary>
public sealed record DeviceHome(Guid HomeId, Guid RoomId, Guid BrokerId);
