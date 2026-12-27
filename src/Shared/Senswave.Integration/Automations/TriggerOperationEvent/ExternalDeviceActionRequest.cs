namespace Senswave.Integration.Automations.TriggerOperationEvent;

public record ExternalDeviceActionRequest
{
    public required Guid HomeId { get; init; }

    public List<TriggerOperationWithValue> OperationsWithValues { get; set; } = [];
}
