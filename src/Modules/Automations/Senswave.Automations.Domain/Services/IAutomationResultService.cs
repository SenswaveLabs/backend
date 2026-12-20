using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationResultService
{
    /// <summary>
    /// Validates the draft's configuration and, for results that act on an operation, checks that the
    /// operation exists and accepts the value. Returns a fresh entity ready to be attached to an automation.
    /// </summary>
    Task<Result<AutomationResult>> Prepare(AutomationResult draft, CancellationToken cancellationToken);
}
