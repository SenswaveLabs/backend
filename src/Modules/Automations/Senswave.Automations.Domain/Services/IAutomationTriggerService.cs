using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationTriggerService
{
    Task<Result<List<AutomationTrigger>>> Prepare(IReadOnlyCollection<AutomationTrigger> drafts, CancellationToken cancellationToken);
}
