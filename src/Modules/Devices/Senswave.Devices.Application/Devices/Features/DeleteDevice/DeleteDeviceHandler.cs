using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Automations.RemoveOperations;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.Devices.Features.DeleteDevice;

public class DeleteDeviceHandler(
    TimeProvider timeProvider,
    IDeviceAccessService accessService,
    IDeviceCommandRepository commandRepository,
    IRequestClient<RemoveOperationsFromAutomationsRequest> removeFromAutomationsClient,
    ILogger<DeleteDeviceHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<DeleteDeviceCommand>
{
    public async Task<Result> Handle(DeleteDeviceCommand request, CancellationToken cancellationToken)
    {
        var accessResult = await accessService.IsOwner(request.UserId, request.DeviceId, cancellationToken);

        if (accessResult.IsFailure)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] User has no access to delete device.", request.DeviceId);
            return Result.Failure(accessResult.Errors);
        }

        var device = await commandRepository.GetDeviceForDeletion(request.DeviceId, cancellationToken);

        if (device == null)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] Device not found for deletion.", request.DeviceId);
            return Result.Failure(DeleteDeviceErrors.DeviceNotFound);
        }

        if (device.Operations.Count > 0)
        {
            var automationsResponse = await removeFromAutomationsClient
                .GetResponse<RemoveOperationsFromAutomationsResponse>(
                    new RemoveOperationsFromAutomationsRequest { OperationIdToName = device.Operations.ToDictionary(x => x.Id, x => x.Name) },
                    cancellationToken);

            if (automationsResponse.Message.IsFailure)
            {
                logger.LogError("[DeviceId: {DeviceId}] Failed to remove operations of the device from automations.", request.DeviceId);
                return Result.Failure(automationsResponse.Message.Error);
            }
        }

        var result = await commandRepository.DeleteDevice(device.Id, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[DeviceId: {DeviceId}] Failed to delete device.",
                request.DeviceId);
            return Result.Failure(DeleteDeviceErrors.FailedToRemove);
        }

        logger.LogInformation("[DeviceId: {DeviceId}] Device deleted successfully.", request.DeviceId);
        await messageBus.Publish(new DeviceTopologyChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = device.HomeReference.HomeId,
            DeviceId = device.Id,
            IsDeleted = true
        }, cancellationToken);
        return Result.Success();
    }
}
