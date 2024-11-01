namespace Senswave.Devices.Api.Devices.Features.GetDevices;

public class OperationDto
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
