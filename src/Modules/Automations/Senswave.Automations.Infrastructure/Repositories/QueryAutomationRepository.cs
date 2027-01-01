using Microsoft.EntityFrameworkCore;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;

namespace Senswave.Automations.Infrastructure.Repositories;

internal sealed class QueryAutomationRepository(AutomationsContext context) : IQueryAutomationRepository
{
    public Task<List<Guid>> GetAutomationIdsByHomeIdAndTrigger(Guid homeId, Guid operationId, CancellationToken cancellationToken) => context.Automations
        .Where(a => a.HomesReference.HomeId == homeId)
        .Where(a => a.Triggers.Any(t => t.OperationId == operationId))
        .Select(a => a.Id)
        .ToListAsync(cancellationToken);

    public Task<List<Guid>> GetAutomationIdsByOperations(IReadOnlyCollection<Guid> operationIds, CancellationToken cancellationToken) => context.Automations
        .Where(a => a.Triggers.Any(t => t.OperationId.HasValue && operationIds.Contains(t.OperationId.Value))
            || a.Conditions.Any(c => operationIds.Contains(c.OperationId))
            || a.Results.Any(r => r.OperationId.HasValue && operationIds.Contains(r.OperationId.Value)))
        .OrderBy(a => a.Id)
        .Select(a => a.Id)
        .ToListAsync(cancellationToken);

    public Task<Automation?> GetAutomationByName(Guid homeId, string name, CancellationToken cancellationToken) => context.Automations
        .Include(x => x.HomesReference)
        .Where(x => x.HomesReference.HomeId == homeId && x.Name == name)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Automation>> GetAutomationByHomeId(Guid homeId, CancellationToken cancellationToken) => context.Automations
        .Include(x => x.HomesReference)
        .Where(x => x.HomesReference.HomeId == homeId)
        .Include(a => a.Conditions)
        .Include(a => a.Results)
        .Include(a => a.Triggers)
        .AsNoTracking()
        .AsSplitQuery()
        .ToListAsync(cancellationToken);

    public Task<Automation?> GetAutomation(Guid automationId, CancellationToken cancellationToken) => context.Automations
        .Where(x => x.Id == automationId)
        .Include(a => a.Conditions)
        .Include(a => a.Results)
        .Include(a => a.Triggers)
        .Include(a => a.HomesReference)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountAutomationsByHome(Guid homeId, CancellationToken cancellationToken) => context.Automations
        .Include(x => x.HomesReference)
        .Where(x => x.HomesReference.HomeId == homeId)
        .CountAsync(cancellationToken);

    public async Task<HomeReference?> GetHomeReference(Guid homeId, CancellationToken cancellationToken)
    {
        return await context.HomeReferences
            .AsNoTracking()
            .FirstOrDefaultAsync(hr => hr.HomeId == homeId, cancellationToken);
    }
}
