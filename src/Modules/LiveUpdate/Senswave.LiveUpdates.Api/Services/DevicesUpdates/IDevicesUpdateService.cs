using Senswave.Integration.Devices.Events;

namespace Senswave.LiveUpdates.Api.Services.DevicesUpdates;

public interface IDevicesUpdateService
{
    Task UpdateDeviceTile(Guid deviceId);
    Task UpdateWidgets(Guid deviceId, List<Guid> widgets);
    Task UpdateDevicePresence(Guid deviceId);
    Task UpdateTopology(DeviceTopologyChangedEvent update, IReadOnlyCollection<string> connectionIds, CancellationToken cancellationToken);
    Task UpdateConfiguration(DeviceConfigurationChangedEvent update, CancellationToken cancellationToken);
    Task UpdatePermissions(DevicePermissionsChangedEvent update, CancellationToken cancellationToken);
}
