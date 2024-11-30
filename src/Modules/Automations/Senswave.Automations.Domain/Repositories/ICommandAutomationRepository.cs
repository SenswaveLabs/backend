using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface ICommandAutomationRepository
{
    public Task SaveAutomation(Automation automation, CancellationToken cancellationToken);
}
