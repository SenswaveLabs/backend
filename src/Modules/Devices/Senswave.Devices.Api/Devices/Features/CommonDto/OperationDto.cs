
namespace Senswave.Devices.Api.Devices.Features.CommonDto;

public record OperationDTO
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
    public DateTime ProcessedAtUtc { get; set; }
}
