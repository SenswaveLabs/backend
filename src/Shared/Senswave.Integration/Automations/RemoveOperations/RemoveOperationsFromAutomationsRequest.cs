namespace Senswave.Integration.Automations.RemoveOperations;

public record RemoveOperationsFromAutomationsRequest
{
    public Dictionary<Guid, string> OperationIdToName { get; init; } = [];
}
