using Microsoft.EntityFrameworkCore;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;

namespace Senswave.Automations.Infrastructure.Repositories;

internal sealed class QueryAutomationRepository(
    AutomationsContext context) 
    : IQueryAutomationRepository
{
    public async Task<IEnumerable<Automation>> GetAutomationsByHomeIdAndCondition(Guid homeId, Guid operationId,
        CancellationToken cancellationToken)
        => await context.Automations
            .Where(a => a.HomesReferenceId == homeId)
            .Where(a => a.Conditions.Select(x => x.OperationId).Contains(operationId))
            .ToListAsync(cancellationToken);

    public async Task<Automation?> GetAutomationByName(Guid homeId, string name, CancellationToken cancellationToken)
        => await context.Automations
            .Where(x => x.HomesReferenceId == homeId && x.View.Name == name)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IList<Automation>> GetAutomationByHomeId(Guid homeId, CancellationToken cancellationToken)
        => await context.Automations
            .Where(x => x.HomesReferenceId == homeId)
            .ToListAsync(cancellationToken);

    public async Task<Automation?> GetAutomation(Guid automationId, CancellationToken cancellationToken)
        => await context.Automations
            .Where(x => x.Id == automationId)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);


}
