using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Options;

namespace Senswave.Automations.Domain.Repositories;

public interface ICommandAutomationRepository
{
    Task<Automation?> GetAutomation(Guid automationId, CancellationToken cancellationToken);
    Task<Automation?> GetAutomationToDelete(Guid automationId, CancellationToken cancellationToken);
    Task<Result> CreateAutomation(Automation automation, CancellationToken cancellationToken);
    Task<Result> UpdateAutomation(Automation automation, CancellationToken cancellationToken);
    Task<Result> DeleteAutomation(Automation automation, CancellationToken cancellationToken);

    /// <summary>
    /// Runs one trigger in one transaction: stores the new value only if it differs from the last one,
    /// then asks <paramref name="conditionsMet"/>, then applies the run limits. A blocked run keeps the new
    /// value; an exception rolls everything back.
    /// </summary>
    Task<TriggerRunOutcome> TryRunTrigger(
        Guid triggerId, Guid automationId, Guid homeReferenceId, string? value,
        Func<CancellationToken, Task<bool>> conditionsMet,
        DateTime nowUtc, LimitsOptions limits, CancellationToken cancellationToken);

    Task<HomeReference?> GetHomeReference(Guid homeId, Guid userId, CancellationToken cancellationToken);
    Task<Result> CreateHomeReference(HomeReference homeReference, CancellationToken cancellationToken);
    Task<Result> DeleteHomeReference(HomeReference homeReference, CancellationToken cancellationToken);
}
