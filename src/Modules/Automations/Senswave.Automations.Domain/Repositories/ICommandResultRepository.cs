using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface ICommandResultRepository
{
    Task<AutomationResult?> GetAutomationResult(Guid resultId, CancellationToken cancellationToken);
    Task<Result> DeleteResult(AutomationResult result, CancellationToken cancellationToken);

    Task<Result> AddResult(AutomationResult result, CancellationToken cancellationToken);
}
