using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataTransfer.Action;

namespace Senswave.Devices.Application.Devices.Services;

public sealed class DeviceTileService(
    IDeviceTileValueAssembler assembler,
    IOperationService operationService,
    IPublishMessageBus bus,
    ILogger<DeviceTileService> logger) : IDeviceTileService
{
    public async Task<Result> Action(Guid deviceId, Guid operationId, string value, CancellationToken cancellationToken)
    {
        var assembingResult = await assembler.Assemble(deviceId, value, cancellationToken);

        if (!assembingResult)
            return Result.Failure(assembingResult.Errors);

        var result = await operationService.AssembleMessageAndSendToDeviceWithProcessedEvent(operationId, assembingResult.Data, cancellationToken);

        if (result)
        {
            //TODO: more events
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
