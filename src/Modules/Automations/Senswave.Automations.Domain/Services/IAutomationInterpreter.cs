using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationInterpreter
{
    /// <summary>
    /// Checks all conditions of the automation. Fails with <c>ConditionsNotMet</c> when a condition
    /// is false, and with <c>ConditionValueMissing</c> or <c>InvalidCondition</c> when a condition
    /// cannot be evaluated.
    /// </summary>
    Task<Result> Interpret(Automation automation, CancellationToken cancellationToken);
}
