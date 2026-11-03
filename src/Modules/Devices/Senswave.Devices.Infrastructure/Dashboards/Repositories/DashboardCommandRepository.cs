using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Devices.Options;

namespace Senswave.Devices.Infrastructure.Dashboards.Repositories;

internal sealed class DashboardCommandRepository(
    DevicesContext context,
    IOptions<DevicesOptions> options,
    ILogger<DashboardCommandRepository> logger) : IDashboardCommandRepository
{
    public async Task<Result> CreateDashboard(Dashboard dashboard, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var lockKey = BitConverter.ToInt64(dashboard.DeviceId.ToByteArray(), 0);
            await context.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock({lockKey})",
                cancellationToken);

            var count = await context.Dashboards.CountAsync(item => item.DeviceId == dashboard.DeviceId, cancellationToken);
            if (count >= options.Value.Limits.DashboardsPerDevice)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(Error.Conflict("DashboardsLimitReached", "The device dashboard limit has been reached."));
            }

            await context.Dashboards.AddAsync(dashboard, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "Failed to create dashboard.");
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> UpdateDashboard(Dashboard dashboard, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var expectedUpdatedAtUtc = dashboard.UpdatedAtUtc;
            dashboard.UpdatedAtUtc = DateTime.UtcNow;
            context.Dashboards.Attach(dashboard);
            context.Dashboards.Update(dashboard);
            context.Entry(dashboard).Property(item => item.UpdatedAtUtc).OriginalValue = expectedUpdatedAtUtc;
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.Conflict("DashboardConcurrencyConflict", "The dashboard was changed by another request. Refresh and retry."));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "Failed to create dashboard.");

            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteDashboard(Guid dashboardId, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var dashboard = await context.Dashboards
                .FirstOrDefaultAsync(x => x.Id == dashboardId, cancellationToken);

            if (dashboard == null)
                return Result.Failure(Error.NotFound("DashboardNotFound", "Dashboard not found."));

            context.Dashboards.Remove(dashboard);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Dashborad: {dashboardId}] Failed to delete dashboard with widgets.", dashboardId);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public Task<Dashboard?> GetDashboard(Guid dashboardId, CancellationToken cancellationToken) => context.Dashboards
        .FirstOrDefaultAsync(x => x.Id == dashboardId, cancellationToken);
}
