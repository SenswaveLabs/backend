using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationTriggerService
{
    Task<Result<AutomationTrigger>> Prepare(AutomationTrigger draft, CancellationToken cancellationToken);
}
