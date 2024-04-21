using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.ValueObjects;

public class OperationValue
{
    public Operation Operation { get; set; }
    public string Value { get; set; }
    public DateTime ProcessedAtUtc { get; set; }
}
