namespace Senswave.Devices.Api.Widgets.Features.Shared;

public class OperationDTO
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
    public DateTime ProcessedAtUtc { get; set; }
}
