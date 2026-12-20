using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationConditionService
{
    /// <summary>
    /// Validates the draft's configuration and checks it against its operation: the operation must exist,
    /// have a type the condition can read and accept every value the condition compares with.
    /// Returns a fresh entity ready to be attached to an automation.
    /// </summary>
    Task<Result<AutomationCondition>> Prepare(AutomationCondition draft, CancellationToken cancellationToken);
}
