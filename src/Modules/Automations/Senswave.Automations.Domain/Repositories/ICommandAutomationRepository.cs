using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface ICommandAutomationRepository
{
    Task<Automation?> GetAutomation(Guid automationId, CancellationToken cancellationToken);
    Task<Result> CreateAutomation(Automation automation, CancellationToken cancellationToken);
    Task<Result> UpdateAutomation(Automation automation, CancellationToken cancellationToken);
    Task<Result> DeleteAutomation(Automation automation, CancellationToken cancellationToken);
}
