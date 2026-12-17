using Microsoft.EntityFrameworkCore;
using Senswave.Devices.Domain.Dashboards.Extensions;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;

namespace Senswave.Devices.Infrastructure.Widgets.Repositories;

public class WidgetCommandRepository(
    DevicesContext context,
    ILogger<WidgetCommandRepository> logger) : IWidgetCommandRepository
{
    public Task<int> CountWidgetsByOperation(Guid operationId, CancellationToken cancellationToken) => context.Widgets
        .CountAsync(x => x.OperationId == operationId, cancellationToken);

    public Task<Operation?> GetOperationWithDevice(Guid operationId, CancellationToken cancellationToken) => context.Operations
        .Include(o => o.Device)
        .Where(o => o.Id == operationId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Widget?> GetWidget(Guid widgetId, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.Id == widgetId)
        .Include(x => x.Operation)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<Result> CreateWidget(Widget widget, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {

            if (widget.Operation != null)
            {
                context.Operations.Attach(widget.Operation);
            }

            await context.Widgets.AddAsync(widget, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Widget: {widgetId}] Failed to create widget.", widget.Id);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> UpdateWidget(Widget widget, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            widget.UpdatedAtUtc = DateTime.UtcNow;
            context.Widgets.Update(widget);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Widget: {widgetId}] Failed to update widget.", widget.Id);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteWidget(Guid widgetId, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var widget = await context.Widgets
                .Where(x => x.Id == widgetId)
                .FirstOrDefaultAsync(cancellationToken);

            if (widget is null)
                return Result.Success();

            context.Widgets.Remove(widget);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Widget: {widgetId}] Failed to delete widget.", widgetId);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result<DeletedWidgetModel>> DeleteWidgetWithPositions(Guid widgetId, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var widget = await context.Widgets
                .Include(x => x.Operation)
                .FirstOrDefaultAsync(x => x.Id == widgetId, cancellationToken);

            if (widget?.Operation is null)
                return Result<DeletedWidgetModel>.Failure(Error.NotFound("WidgetNotFound", "Widget not found."));

            var dashboards = await context.Dashboards
                .Where(x => x.DeviceId == widget.Operation.DeviceId)
                .ToListAsync(cancellationToken);

            var changedDashboards = dashboards
                .Where(dashboard => dashboard.RemoveWidgets([widgetId]))
                .ToList();

            changedDashboards.ForEach(dashboard => dashboard.UpdatedAtUtc = DateTime.UtcNow);

            context.Widgets.Remove(widget);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<DeletedWidgetModel>.Success(new DeletedWidgetModel
            {
                DeviceId = widget.Operation.DeviceId,
                WidgetId = widget.Id,
                ChangedDashboardIds = [.. changedDashboards.Select(dashboard => dashboard.Id)]
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Widget: {widgetId}] Failed to delete widget with its positions.", widgetId);
            await transaction.RollbackAsync(cancellationToken);
            return Result<DeletedWidgetModel>.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public Task<bool> WidgetNameUsed(Guid operationId, string name, CancellationToken cancellationToken) => context.Widgets
        .Where(x => x.OperationId == operationId)
        .Where(x => x.Name == name)
        .AnyAsync(cancellationToken);
}
