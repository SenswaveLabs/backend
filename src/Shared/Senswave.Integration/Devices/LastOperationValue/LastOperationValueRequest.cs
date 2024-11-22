namespace Senswave.Integration.Devices.LastOperationValue;

public record LastOperationValueRequest
{
    public Guid OperationId = Guid.Empty;
}