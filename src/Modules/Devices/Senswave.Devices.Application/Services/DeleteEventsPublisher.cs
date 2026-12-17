using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Services;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Services;

internal sealed class DeleteEventsPublisher(IPublishMessageBus messageBus) : IDeleteEventsPublisher
{
    public async Task WidgetDeleted(DeletedWidgetModel deleted, CancellationToken cancellationToken)
    {
        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            DeviceId = deleted.DeviceId,
            WidgetId = deleted.WidgetId,
            ChangeType = DeviceConfigurationChangeType.Widgets,
            Change = DeviceChangeKind.Deleted
        }, cancellationToken);

        await DashboardsChanged(deleted.DeviceId, deleted.ChangedDashboardIds, cancellationToken);
    }

    public async Task OperationDeleted(DeletedOperationModel deleted, CancellationToken cancellationToken)
    {
        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            DeviceId = deleted.DeviceId,
            OperationId = deleted.Operation.Id,
            ChangeType = DeviceConfigurationChangeType.Operations,
            Change = DeviceChangeKind.Deleted
        }, cancellationToken);

        foreach (var widgetId in deleted.DeletedWidgetIds)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                DeviceId = deleted.DeviceId,
                WidgetId = widgetId,
                ChangeType = DeviceConfigurationChangeType.Widgets,
                Change = DeviceChangeKind.Deleted
            }, cancellationToken);
        }

        await DashboardsChanged(deleted.DeviceId, deleted.ChangedDashboardIds, cancellationToken);

        if (deleted.DeviceChanged)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                DeviceId = deleted.DeviceId,
                ChangeType = DeviceConfigurationChangeType.Metadata,
                Change = DeviceChangeKind.Updated
            }, cancellationToken);
        }

        await OperationsDeleted(deleted.HomeId, [deleted.Operation], cancellationToken);
    }

    public async Task DeviceDeleted(DeletedDeviceModel deleted, CancellationToken cancellationToken)
    {
        await messageBus.Publish(new DeviceTopologyChangedEvent
        {
            HomeId = deleted.HomeId,
            DeviceId = deleted.DeviceId,
            IsDeleted = true
        }, cancellationToken);

        await OperationsDeleted(deleted.HomeId, deleted.Operations, cancellationToken);
    }

    public async Task HomeDevicesDeleted(Guid homeId, List<DeletedDeviceModel> deleted, CancellationToken cancellationToken)
    {
        foreach (var device in deleted)
        {
            await messageBus.Publish(new DeviceTopologyChangedEvent
            {
                HomeId = homeId,
                DeviceId = device.DeviceId,
                IsDeleted = true
            }, cancellationToken);
        }

        await OperationsDeleted(homeId, [.. deleted.SelectMany(device => device.Operations)], cancellationToken);
    }

    private async Task DashboardsChanged(Guid deviceId, List<Guid> dashboardIds, CancellationToken cancellationToken)
    {
        foreach (var dashboardId in dashboardIds)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                DeviceId = deviceId,
                DashboardId = dashboardId,
                ChangeType = DeviceConfigurationChangeType.Dashboards,
                Change = DeviceChangeKind.Updated
            }, cancellationToken);
        }
    }

    private async Task OperationsDeleted(Guid homeId, List<OperationIdentityModel> operations, CancellationToken cancellationToken)
    {
        if (operations.Count == 0)
            return;

        await messageBus.Publish(new OperationsDeletedEvent
        {
            HomeId = homeId,
            Operations = [.. operations.Select(operation => new DeletedOperation
            {
                Id = operation.Id,
                Name = operation.Name
            })]
        }, cancellationToken);
    }
}
