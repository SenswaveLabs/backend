using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataTransfer.Action;

namespace Senswave.Devices.Application.Devices.Services;

public sealed class DeviceTileService(
    IOperationService operationService,
    IPublishMessageBus bus,
    ILogger<DeviceTileService> logger) : IDeviceTileService
{
    public async Task<Result> Action(Guid deviceId, Guid operationId, string value, CancellationToken cancellationToken)
    {
        // TODO: If more operation extend service here

        var result = await operationService.AssembleMessageAndSendToDeviceWithProcessedEvent(operationId, value, cancellationToken);

        if (result)
        {
            var message = new DeviceTileActionEvent()
            {
                DeviceId = deviceId,
                Value = result.Data.Value
            };

            await bus.Publish(message, cancellationToken);

            return Result.Success();
        }

        logger.LogError("Failed to send message");

        return Result.Failure(result.Errors);
    }
}
