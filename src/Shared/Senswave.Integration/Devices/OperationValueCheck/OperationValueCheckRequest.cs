namespace Senswave.Integration.Devices.OperationValueCheck;

public record OperationValueCheckRequest
{
    public IList<OperationValueCheckItem> Checks { get; init; } = [];
}
