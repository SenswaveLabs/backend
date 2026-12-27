using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationActionService
{
    Task ProcessAutomationWithEvent(
        Guid homeId,
        IList<Automation> automations,
        Guid operationId,
        JsonNode? value,
        CancellationToken cancellationToken);
}
