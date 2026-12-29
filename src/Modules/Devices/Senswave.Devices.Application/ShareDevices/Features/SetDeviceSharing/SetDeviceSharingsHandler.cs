using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Devices.Events;
using Senswave.Integration.Homes.HomeShared;
using Senswave.Integration.User;

namespace Senswave.Devices.Application.ShareDevices.Features.SetDeviceSharing;

public class SetDeviceSharingsHandler(
    TimeProvider timeProvider,
    IDeviceAccessService accessService,
    IRequestClient<UserByEmailRequest> userIdRequestClient,
    IRequestClient<HomeSharedRequest> isHomeSharedRequestClient,
    IDeviceSharingCommandRepository commandRepository,
    IDeviceSharingQueryRepository queryRepository,
    ILogger<SetDeviceSharingsHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<SetDeviceSharingsCommand>
{
    public async Task<Result> Handle(SetDeviceSharingsCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.DeviceId, cancellationToken);

        if (!isOwner)
            return Result.Failure(isOwner.Errors);

        var friendIdRequest = new UserByEmailRequest
        {
            Email = request.FriendEmail
        };

        var friendIdResponse = await userIdRequestClient.GetResponse<UserByEmailResponse>(friendIdRequest, cancellationToken);

        if (friendIdResponse.Message.IsFailure)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] Failed to find user by email.", request.DeviceId);
            return Result.Failure(SetDeviceSharingsErrors.UserNotFound);
        }

        if (friendIdResponse.Message.UserId == request.UserId)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] Attempted to share device with self.", request.DeviceId);
            return Result.Failure(SetDeviceSharingsErrors.SelfSharing);
        }

        var device = await queryRepository.GetDevice(request.DeviceId, cancellationToken);

        if (device is null)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] Device not found.", request.DeviceId);
            return Result.Failure(SetDeviceSharingsErrors.DeviceNotFound);
        }

        var homeSharedRequest = new HomeSharedRequest
        {
            UserId = friendIdResponse.Message.UserId,
            HomeId = device.HomeReference.HomeId
        };

        var isHomeSharedRequest = await isHomeSharedRequestClient.GetResponse<HomeSharedResponse>(homeSharedRequest, cancellationToken);

        if (isHomeSharedRequest.Message.IsFailure)
        {
            logger.LogWarning("[DeviceId: {DeviceId}] [FriendId: {FriendId}] Failed to check if home is shared with friend.", request.DeviceId, friendIdResponse.Message.UserId);
            return Result.Failure(SetDeviceSharingsErrors.HomeNotShared);
        }

        var result = await commandRepository.CreateOrUpdateDeviceSharing(friendIdResponse.Message.UserId, request.DeviceId, request.SharingType, cancellationToken);

        if (!result)
        {
            logger.LogError("[DeviceId: {DeviceId}] [FriendId: {FriendId}] Failed to create or update device sharing for friend.",
                request.DeviceId,
                friendIdResponse.Message.UserId);

            return Result.Failure(SetDeviceSharingsErrors.SharingCreationFailed);
        }

        logger.LogInformation("[DeviceId: {DeviceId}] [FriendId: {FriendId}] Device sharing updated successfully for friend.",
            request.DeviceId,
            friendIdResponse.Message.UserId);

        await messageBus.Publish(new DevicePermissionsChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = request.DeviceId,
            ActorUserId = request.UserId,
            UserId = friendIdResponse.Message.UserId
        }, cancellationToken);

        return Result.Success();
    }
}
