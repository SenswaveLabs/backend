namespace Senswave.Integration.Automations.TriggerOperationEvent;

public record TriggerOperationByAutomationRequest
{
    public IEnumerable<TriggerOperationWithValue> OperationsWithValues { get; set; } = new List<TriggerOperationWithValue>();
}