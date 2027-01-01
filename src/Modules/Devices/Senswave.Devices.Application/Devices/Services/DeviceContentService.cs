using Senswave.Devices.Domain.Dashboards.Factories;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Devices.Services;

internal sealed class DeviceContentService(
    IDeviceUnitOfWork unitOfWork,
    DeviceTileFactory tileFactory,
    DashboardFactory dashboardFactory,
    ILogger<DeviceContentService> logger) : IDeviceContentService
{
    public async Task<Result<RemovedContent>> RemoveOperation(
        Guid deviceId, Guid operationId, CancellationToken cancellationToken)
    {
        try
        {
            await using var transaction = await unitOfWork.Begin(cancellationToken);

            var locked = await unitOfWork.LockDevice(deviceId, cancellationToken);

            if (locked.IsFailure)
                return Result<RemovedContent>.Failure(locked.Errors);

            var device = locked.Data;
            var operation = device.Operations.FirstOrDefault(x => x.Id == operationId);

            if (operation is null)
                return Result<RemovedContent>.Failure(DeviceContentErrors.OperationNotFound);

            var tileUsesOperation = TileUsesOperation(device, operationId);
            var presenceUsesOperation = device.Presence.OperationId == operationId;

            if (tileUsesOperation)
                device.Tile.Reset();

            if (presenceUsesOperation)
                device.Presence.Reset();

            List<Guid> widgetIds = [.. operation.Widgets.Select(x => x.Id)];
            var changedDashboardIds = RemoveFromDashboards(device, widgetIds);

            // The keys of the tile and presence cascade from the operation. Save the reset first, or the
            // database deletes these rows together with the operation.
            await unitOfWork.Save(cancellationToken);

            device.Operations.Remove(operation);
            await unitOfWork.Save(cancellationToken);
            await transaction.Commit(cancellationToken);

            return Result<RemovedContent>.Success(
                new RemovedContent(widgetIds, changedDashboardIds, tileUsesOperation || presenceUsesOperation));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "[DeviceId: {DeviceId}] [OperationId: {OperationId}] Failed to remove operation.", deviceId, operationId);
            return Result<RemovedContent>.Failure(DeviceContentErrors.FailedToSave);
        }
    }

    public async Task<Result<RemovedContent>> RemoveWidget(
        Guid deviceId, Guid widgetId, CancellationToken cancellationToken)
    {
        try
        {
            await using var transaction = await unitOfWork.Begin(cancellationToken);

            var locked = await unitOfWork.LockDevice(deviceId, cancellationToken);

            if (locked.IsFailure)
                return Result<RemovedContent>.Failure(locked.Errors);

            var device = locked.Data;
            var operation = device.Operations.FirstOrDefault(x => x.Widgets.Any(widget => widget.Id == widgetId));

            if (operation is null)
                return Result<RemovedContent>.Failure(DeviceContentErrors.WidgetNotFound);

            var changedDashboardIds = RemoveFromDashboards(device, [widgetId]);
            operation.Widgets.RemoveAll(x => x.Id == widgetId);

            await unitOfWork.Save(cancellationToken);
            await transaction.Commit(cancellationToken);

            return Result<RemovedContent>.Success(new RemovedContent([widgetId], changedDashboardIds, false));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "[DeviceId: {DeviceId}] [WidgetId: {WidgetId}] Failed to remove widget.", deviceId, widgetId);
            return Result<RemovedContent>.Failure(DeviceContentErrors.FailedToSave);
        }
    }

    private bool TileUsesOperation(Device device, Guid operationId)
    {
        if (device.Tile.SwitchOperationId == operationId || device.Tile.DisplayableOperationId == operationId)
            return true;

        // The extra readings of a Display tile are only in its configuration.
        var tile = tileFactory.Create(device);

        return tile.IsSuccess && tile.Data.OperationIds.Contains(operationId);
    }

    private List<Guid> RemoveFromDashboards(Device device, List<Guid> widgetIds)
    {
        var changedDashboardIds = new List<Guid>();

        foreach (var entity in device.Dashboards)
        {
            var dashboard = dashboardFactory.Create(entity);

            if (dashboard.IsFailure)
            {
                logger.LogWarning("[DashboardId: {DashboardId}] Dashboard can not be read, its widgets were not removed.", entity.Id);
                continue;
            }

            var removedCount = widgetIds.Count(widgetId => dashboard.Data.RemoveWidget(widgetId).IsSuccess);

            if (removedCount == 0)
                continue;

            dashboard.Data.ToDashboard();
            changedDashboardIds.Add(entity.Id);
        }

        return changedDashboardIds;
    }
}
