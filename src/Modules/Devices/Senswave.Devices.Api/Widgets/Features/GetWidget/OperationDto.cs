namespace Senswave.Devices.Api.Widgets.Features.GetWidget;

public class OperationDto
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
    public DateTime ProcessedAtUtc { get; set; }
}
