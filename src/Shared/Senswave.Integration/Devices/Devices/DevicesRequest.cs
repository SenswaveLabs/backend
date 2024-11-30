namespace Senswave.Integration.Devices.HomeAccessDevices;

public record DevicesRequest
{
    public Guid HomeId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;
}
