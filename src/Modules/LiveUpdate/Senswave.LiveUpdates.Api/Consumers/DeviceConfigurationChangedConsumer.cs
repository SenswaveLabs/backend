using Senswave.Integration.Devices.Events;
using Senswave.LiveUpdates.Api.Services.DevicesUpdates;

namespace Senswave.LiveUpdates.Api.Consumers;

internal sealed class DeviceConfigurationChangedConsumer(IDevicesUpdateService service) : IConsumer<DeviceConfigurationChangedEvent>
{
    public Task Consume(ConsumeContext<DeviceConfigurationChangedEvent> context) =>
        service.UpdateConfiguration(context.Message, context.CancellationToken);
}
