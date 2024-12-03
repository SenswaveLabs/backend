using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Infrastructure.Dashboards.Repositories;

internal sealed class DashboardCommandRepository(DevicesContext context,
    ILogger<DashboardCommandRepository> logger) : IDashboardCommandRepository
{
    public async Task SaveDashboard(Dashboard dashboard, CancellationToken cancellationToken)
    {
        await context.Dashboards.AddAsync(dashboard, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task UploadDashboard(Dashboard dashboard, CancellationToken cancellationToken)
    {
        context.Dashboards.Update(dashboard);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Result> DeleteDashboardWithWidgets(Guid dashboardId, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var dashboard = await context.Dashboards
                .Include(x => x.Widgets)
                .FirstOrDefaultAsync(x => x.Id == dashboardId, cancellationToken);

            if (dashboard == null)
            {
                return Result.Failure(Error.NotFound("DashboardNotFound"));
            }

            // Remove widgets and dashboard
            context.Widgets.RemoveRange(dashboard.Widgets);
            context.Dashboards.Remove(dashboard);

            await context.SaveChangesAsync(cancellationToken);

            // Commit transaction
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Dashborad: {dashboardId}] Failed to delete dashboard with widgets.", dashboardId);
            return Result.Failure(Error.ServerError("TransactionFailed", ex.Message));
        }
    }
}