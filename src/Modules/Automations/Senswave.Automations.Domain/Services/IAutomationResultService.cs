using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationResultService
{
    /// <summary>
    /// Validates the configuration of each draft and, for results that act on an operation, checks that the
    /// operation exists and accepts the value. Returns fresh entities, in the order of the drafts, ready to be attached to an automation.
    /// </summary>
    Task<Result<List<AutomationResult>>> Prepare(IReadOnlyCollection<AutomationResult> drafts, CancellationToken cancellationToken);
}
