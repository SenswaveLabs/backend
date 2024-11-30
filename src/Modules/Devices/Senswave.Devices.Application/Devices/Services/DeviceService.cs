using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataTransfer.Action;

namespace Senswave.Devices.Application.Devices.Services;

public sealed class DeviceService(
    IDevicesQueryRepository repository,
    IDeviceTileValueAssembler assembler,
    IOperationService operationService,
    IPublishMessageBus bus,
    ILogger<DeviceService> logger) : IDeviceService
{
    public async Task<Result> TileAction(Guid deviceId, Guid operationId, string value, CancellationToken cancellationToken)
    {
        var assembingResult = await assembler.Assemble(deviceId, value, cancellationToken);

        if (!assembingResult)
            return Result.Failure(assembingResult.Errors);

        var result = await operationService.AssembleMessageAndSendToDeviceWithProcessedEvent(operationId, assembingResult.Data, cancellationToken);

        if (result)
        {
            var message = new DeviceTileActionEvent()
            {
                DeviceId = deviceId
            };

            await bus.Publish(message, cancellationToken);

            return Result.Success();
        }

        logger.LogError("Failed to send message");

        return Result.Failure(result.Errors);
    }

    public async Task OperationAction(List<Guid> operationIds, CancellationToken cancellationToken)
    {
        if (operationIds.Count == 0)
            return;

        var device = await repository.GetDeviceByOperationsIfTileOperationAction(operationIds, cancellationToken);

        if (device is null)
            return;

        var message = new DeviceTileActionEvent()
        {
            DeviceId = device.Id
        };

        await bus.Publish(message, cancellationToken);
    }
}
