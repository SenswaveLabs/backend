using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Devices.Events;

namespace Senswave.Devices.Application.ShareDevices.Features.DeleteDeviceSharing;

public class DeleteDeviceSharingHandler(
    TimeProvider timeProvider,
    IDeviceAccessService accessService,
    IDeviceSharingCommandRepository sharingRepository,
    ILogger<DeleteDeviceSharingHandler> logger,
    IPublishMessageBus messageBus)
    : ICommandHandler<DeleteDeviceSharingCommand>
{
    public async Task<Result> Handle(DeleteDeviceSharingCommand request, CancellationToken cancellationToken)
    {
        var deviceSharing = await sharingRepository.GetDeviceSharing(request.DeviceSharingId, cancellationToken);

        if (deviceSharing == null)
        {
            logger.LogWarning("[User: {UserId}] Device sharing not found: {DeviceSharingId}", request.UserId, request.DeviceSharingId);
            return Result.Failure(DeleteDeviceSharingErrors.DeviceSharingNotFound);
        }

        var isOwner = await accessService.IsOwner(
            request.UserId, deviceSharing.DeviceId, DeleteDeviceSharingErrors.DeviceSharingNotFound, cancellationToken);

        if (!isOwner)
            return Result.Failure(isOwner.Errors);

        var result = await sharingRepository.DeleteDeviceSharing(deviceSharing, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[User: {UserId}] Failed to delete device sharing: {DeviceSharingId}", request.UserId, request.DeviceSharingId);
            return Result.Failure(result.Errors);
        }

        logger.LogInformation("[User: {UserId}] Device sharing deleted successfully: {DeviceSharingId}", request.UserId, request.DeviceSharingId);
        await messageBus.Publish(new DevicePermissionsChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = deviceSharing.DeviceId,
            ActorUserId = request.UserId,
            UserId = deviceSharing.UserId
        }, cancellationToken);
        return Result.Success();
    }
}
