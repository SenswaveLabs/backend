using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Models;

public record OperationAssembledModel
{
    public string Payload { get; set; }

    public OperationValue Value { get; set; }
}
