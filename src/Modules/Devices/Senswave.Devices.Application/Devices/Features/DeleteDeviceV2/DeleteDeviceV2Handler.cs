using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Services;

namespace Senswave.Devices.Application.Devices.Features.DeleteDeviceV2;

public class DeleteDeviceV2Handler(
    IDeviceAccessService accessService,
    IDeviceCommandRepository commandRepository,
    IDeleteEventsPublisher eventsPublisher,
    ILogger<DeleteDeviceV2Handler> logger) : ICommandHandler<DeleteDeviceV2Command>
{
    public async Task<Result> Handle(DeleteDeviceV2Command request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.DeviceId, cancellationToken);

        if (isOwner.IsFailure)
        {
            logger.LogWarning("[User: {userId}] [Device: {deviceId}] User cannot delete the device.",
                request.UserId,
                request.DeviceId);
            return Result.Failure(isOwner.Errors);
        }

        var deleted = await commandRepository.DeleteDeviceWithDependents(request.DeviceId, cancellationToken);

        if (deleted.IsFailure)
        {
            logger.LogError("[User: {userId}] [Device: {deviceId}] Failed to delete device.",
                request.UserId,
                request.DeviceId);
            return Result.Failure(deleted.Errors);
        }

        logger.LogInformation("[User: {userId}] [Device: {deviceId}] Device deleted with {count} operations.",
            request.UserId,
            request.DeviceId,
            deleted.Data.Operations.Count);

        await eventsPublisher.DeviceDeleted(deleted.Data, cancellationToken);
        return Result.Success();
    }
}
