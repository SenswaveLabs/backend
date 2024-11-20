namespace Senswave.Devices.Domain.Operations.Models;

public record OperationAssembledModel
{
    public object Payload { get; set; }
    public string Value { get; set; } = string.Empty;
}
