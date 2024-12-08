using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Repositories;

public interface IQueryAutomationRepository
{

    public Task<IEnumerable<Automation>> GetAutomationsByHomeIdAndCondition(Guid homeId, Guid operationId,
        CancellationToken cancellationToken);

    public Task<Automation?> GetAutomationByName(Guid homeId, string name, CancellationToken cancellationToken);

    public Task<IList<Automation>> GetAutomationByHomeId(Guid homeId, CancellationToken cancellationToken);

    public Task<Automation?> GetAutomation(Guid automationId, CancellationToken cancellationToken);
}
