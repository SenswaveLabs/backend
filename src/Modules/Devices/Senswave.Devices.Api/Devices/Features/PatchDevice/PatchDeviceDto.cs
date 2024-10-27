namespace Senswave.Devices.Api.Devices.Features.PatchDevice;

public class PatchDeviceDto
{
    public Guid? RoomId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;


    public Guid OperationId { get; set; } = Guid.Empty;
    public string Type { get; set; } = string.Empty;
    public string Configuration { get; set; } = string.Empty;
}