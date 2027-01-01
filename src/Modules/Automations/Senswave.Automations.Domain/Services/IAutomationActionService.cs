namespace Senswave.Automations.Domain.Services;

public interface IAutomationActionService
{
    Task ProcessAutomationWithEvent(
        IReadOnlyCollection<Guid> automationIds,
        Guid operationId,
        JsonNode? value,
        CancellationToken cancellationToken);
}
