using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Widgets.Models;

namespace Senswave.Devices.Domain.Services;

/// <summary>
/// Announces deletes to other modules and apps. Call it after the delete has been saved.
/// </summary>
public interface IDeleteEventsPublisher
{
    /// <summary>
    /// Publishes the widget and the dashboards that changed with it.
    /// </summary>
    Task WidgetDeleted(DeletedWidgetModel deleted, CancellationToken cancellationToken);

    /// <summary>
    /// Publishes the operation, its widgets, the dashboards and the tile that changed with it,
    /// then the deleted operation for other modules.
    /// </summary>
    Task OperationDeleted(DeletedOperationModel deleted, CancellationToken cancellationToken);

    /// <summary>
    /// Publishes the deleted device, then its deleted operations for other modules.
    /// </summary>
    Task DeviceDeleted(DeletedDeviceModel deleted, CancellationToken cancellationToken);

    /// <summary>
    /// Publishes each device deleted with its home, then all their deleted operations in one event,
    /// because automations in other homes can use them.
    /// </summary>
    Task HomeDevicesDeleted(Guid homeId, List<DeletedDeviceModel> deleted, CancellationToken cancellationToken);
}
