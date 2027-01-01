namespace Senswave.Integration.Devices.RemoveHomeDevices;

public record RemoveHomeDevicesRequest
{
    public Guid HomeId { get; init; }
}
