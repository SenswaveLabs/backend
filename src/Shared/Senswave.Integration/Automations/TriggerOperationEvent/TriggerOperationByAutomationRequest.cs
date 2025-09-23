namespace Senswave.Integration.Automations.TriggerOperationEvent;

public record TriggerOperationByAutomationRequest
{
    public List<TriggerOperationWithValue> OperationsWithValues { get; set; } = [];
}