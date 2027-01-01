namespace Senswave.Integration.Devices.LastOperationValues;

public record LastOperationValuesRequest
{
    public HashSet<Guid> OperationIds { get; set; } = [];
}
