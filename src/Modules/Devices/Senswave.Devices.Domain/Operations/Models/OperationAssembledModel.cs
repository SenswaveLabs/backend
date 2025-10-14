using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Models;

public record OperationAssembledModel
{
    public string Payload { get; set; } = string.Empty;

    public OperationValue Value { get; set; } = new();
}
