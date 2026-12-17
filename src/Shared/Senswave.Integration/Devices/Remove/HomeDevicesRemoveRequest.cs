namespace Senswave.Integration.Devices.Remove;

/// <summary>
/// Asks Devices to delete every device of one home. Sent before the home is deleted.
/// </summary>
public record HomeDevicesRemoveRequest
{
    public Guid HomeId { get; init; } = Guid.Empty;
}
