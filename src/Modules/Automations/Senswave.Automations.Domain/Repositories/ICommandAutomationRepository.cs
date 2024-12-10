using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface ICommandAutomationRepository
{
    public Task<Automation?> GetAutomationReference(Guid automationId, CancellationToken cancellationToken);
    
    public Task<Result> SaveAutomation(Automation automation, CancellationToken cancellationToken);
    public Task<Result> DeleteAutomation(Automation automation, CancellationToken cancellationToken);
}
