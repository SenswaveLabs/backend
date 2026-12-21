using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface ICommandTriggerRepository
{
    Task<AutomationTrigger?> GetAutomationTrigger(Guid triggerId, CancellationToken cancellationToken);

    Task<Result> AddAutomationTrigger(AutomationTrigger automationTrigger, CancellationToken cancellationToken);

    Task<Result> DeleteAutomationTrigger(AutomationTrigger automationTrigger, CancellationToken cancellationToken);
}
