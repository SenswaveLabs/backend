namespace Senswave.Devices.Api.Devices.Contracts.GetDevices;

public class ListItemOperationDto
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
    public DateTime ProcessedAtUtc { get; set; }
}
