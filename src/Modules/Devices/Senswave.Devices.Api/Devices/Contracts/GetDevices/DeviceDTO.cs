namespace Senswave.Devices.Api.Devices.Contracts.GetDevices;

public record DeviceDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }
    public OperationDTO? Operation { get; set; }
}
