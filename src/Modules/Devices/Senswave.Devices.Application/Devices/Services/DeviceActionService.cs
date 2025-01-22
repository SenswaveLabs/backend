using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataTransfer.Action;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Devices.Services;

public sealed class DeviceActionService(
    IDeviceQueryRepository repository,
    IDeviceService deviceService,
    IOperationProcessingService operationService,
    IPublishMessageBus bus,
    ILogger<DeviceActionService> logger) : IDeviceActionService
{
    public async Task<Result> TileAction(Guid deviceId, Guid operationId, JsonNode value, CancellationToken cancellationToken)
    {
        var assembingResult = await deviceService.Assemble(deviceId, value, cancellationToken);

        if (!assembingResult)
            return Result.Failure(assembingResult.Errors);

        var result = await operationService.AssembleMessageAndSendToDeviceWithEvent(operationId, assembingResult.Data, cancellationToken);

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

    public async Task DeviceTileActionEvent(List<Guid> operationIds, CancellationToken cancellationToken)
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
