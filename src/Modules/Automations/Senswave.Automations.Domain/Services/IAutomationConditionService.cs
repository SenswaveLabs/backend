using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationConditionService
{
    /// <summary>
    /// Validates the configuration of each draft and checks it against its operation: the operation must exist,
    /// have a type the condition can read and accept every value the condition compares with.
    /// Returns fresh entities, in the order of the drafts, ready to be attached to an automation.
    /// </summary>
    Task<Result<List<AutomationCondition>>> Prepare(IReadOnlyCollection<AutomationCondition> drafts, CancellationToken cancellationToken);
}
