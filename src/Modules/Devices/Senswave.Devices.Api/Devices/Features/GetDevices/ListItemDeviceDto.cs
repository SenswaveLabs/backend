
namespace Senswave.Devices.Api.Devices.Contracts.GetDevices;

public class ListItemDeviceDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }
    public ListItemOperationDto? Operation { get; set; }
}
