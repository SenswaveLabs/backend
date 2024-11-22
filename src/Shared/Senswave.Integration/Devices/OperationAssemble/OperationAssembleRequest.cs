namespace Senswave.Integration.Devices.OperationAssemble;

public record OperationAssembleRequest
{
    public Guid OperationId { get; set; } = Guid.Empty;

    public string Value { get; set; } = string.Empty;
}