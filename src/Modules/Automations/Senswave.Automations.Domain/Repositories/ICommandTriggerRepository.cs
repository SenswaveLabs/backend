using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface ICommandTriggerRepository
{
    Task<AutomationTrigger?> GetAutomationTrigger(Guid triggerId, CancellationToken cancellationToken);

    /// <summary>Adds a trigger. Returns a conflict when the automation already has a trigger on the operation.</summary>
    Task<Result> AddAutomationTrigger(AutomationTrigger automationTrigger, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a trigger under the automation row lock. Returns a validation error with the code
    /// <c>DeleteLastTrigger</c> when it is the last trigger of the automation, and a not found error
    /// with the code <c>AutomationTriggerNotFound</c> when the automation no longer exists.
    /// </summary>
    Task<Result> DeleteAutomationTrigger(AutomationTrigger automationTrigger, CancellationToken cancellationToken);
}
