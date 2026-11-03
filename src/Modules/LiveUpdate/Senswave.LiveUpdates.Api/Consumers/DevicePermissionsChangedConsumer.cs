using Senswave.Integration.Devices.Events;
using Senswave.LiveUpdates.Api.Services.DevicesUpdates;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class DevicePermissionsChangedConsumer(
    IDevicesUpdateService service) : IConsumer<DevicePermissionsChangedEvent>
{
    public Task Consume(ConsumeContext<DevicePermissionsChangedEvent> context) =>
        service.UpdatePermissions(context.Message, context.CancellationToken);
}
