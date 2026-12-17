using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface ICommandConditionRepository
{
    Task<AutomationCondition?> GetAutomationCondition(Guid conditionId, CancellationToken cancellationToken);
    Task<Result> DeleteAutomationCondition(AutomationCondition automationCondition, CancellationToken cancellationToken);
    Task<Result> AddAutomationCondition(AutomationCondition automationCondition, CancellationToken cancellationToken);
}
