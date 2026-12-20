using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationTriggerService
{
    /// <summary>
    /// Validates the draft through the trigger factory and checks that the operation exists. Returns a fresh
    /// entity whose <see cref="AutomationTrigger.LastValue"/> is the operation's current value as compact JSON,
    /// or null when it has none.
    /// </summary>
    Task<Result<AutomationTrigger>> Prepare(AutomationTrigger draft, CancellationToken cancellationToken);
}
