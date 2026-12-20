using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationActionService
{
    /// <summary>
    /// Runs every enabled automation that has a trigger on the operation, when the value changed, the
    /// conditions are met and the run limits allow it, then publishes the results of the automations that ran.
    /// </summary>
    Task ProcessAutomationWithEvent(
        IList<Automation> automations,
        Guid operationId,
        JsonNode? value,
        CancellationToken cancellationToken);
}
