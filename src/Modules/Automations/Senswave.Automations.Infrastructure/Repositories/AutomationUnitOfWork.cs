using Microsoft.EntityFrameworkCore;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Runs;
using Senswave.Infrastructure.Persistence;

namespace Senswave.Automations.Infrastructure.Repositories;

internal sealed class AutomationUnitOfWork(AutomationsContext context)
    : EfUnitOfWork<AutomationsContext>(context), IAutomationUnitOfWork
{
    public async Task<Result<Automation>> LockAutomation(Guid automationId, CancellationToken cancellationToken)
    {
        if (!await Context.LockAutomation(automationId, cancellationToken))
            return Result<Automation>.Failure(AutomationRunErrors.AutomationNotFound);

        var automation = await Context.Automations
            .Where(x => x.Id == automationId)
            .Include(x => x.Triggers)
            .Include(x => x.Conditions)
            .Include(x => x.Results)
            .Include(x => x.HomesReference)
            .FirstAsync(cancellationToken);

        return Result<Automation>.Success(automation);
    }

    public async Task LockHome(HomeReference home, CancellationToken cancellationToken)
    {
        await Context.Database
            .SqlQuery<int>($@"SELECT 1 AS ""Value"" FROM ""Automations"".""HomeReferences"" WHERE ""Id"" = {home.Id} FOR NO KEY UPDATE")
            .ToListAsync(cancellationToken);

        // The home was loaded before the lock, so another run may have counted itself since then.
        await Context.Entry(home).ReloadAsync(cancellationToken);
    }
}
