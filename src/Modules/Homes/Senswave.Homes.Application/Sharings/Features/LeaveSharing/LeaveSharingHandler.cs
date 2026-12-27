using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.Sharings.Repositories;
using Senswave.Integration.Devices.RemoveDeviceSharings;

namespace Senswave.Homes.Application.Sharings.Features.LeaveSharing;

public class LeaveSharingHandler(
    TimeProvider timeProvider,
    IHomeAccessService accessService,
    IRequestClient<RemoveDeviceSharingsRequest> removeDeviceSharingsClient,
    IHomeSharingCommandRepository repository,
    IHomeQueryRepository homeQueryRepository,
    ILogger<LeaveSharingHandler> logger,
    IPublishMessageBus messageBus)
    : ICommandHandler<LeaveSharingCommand>
{
    public async Task<Result> Handle(LeaveSharingCommand request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.HomeId, cancellationToken);

        if (!canDisplay)
            return Result.Failure(canDisplay.Errors);

        var homeSharing = await repository.GetHomeSharingForUser(request.HomeId, request.UserId, cancellationToken);

        if (homeSharing is null)
        {
            logger.LogWarning("[Home Sharing] Not found for user {userId} in home {homeId}", request.UserId, request.HomeId);
            return Result.Failure(LeaveSharingErrors.FailedToLeaveHome);
        }

        var removeSharingsRequest = new RemoveDeviceSharingsRequest
        {
            UserId = request.UserId,
            HomeReferenceId = request.HomeId
        };

        var response = await removeDeviceSharingsClient.GetResponse<RemoveDeviceSharingsResponse>(removeSharingsRequest, cancellationToken);

        if (!response.Message.IsSuccess)
        {
            logger.LogError("[Home Sharing] Failed to remove device sharings for user {userId} in home {homeId}", request.UserId, request.HomeId);
            return Result.Failure(LeaveSharingErrors.FailedToLeaveHome);
        }

        var result = await repository.DeleteSharing(homeSharing, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[Home Sharing] Failed to leave home sharing for user {userId} in home {homeId}", request.UserId, request.HomeId);
            return Result.Failure(result.Errors);
        }

        logger.LogInformation("[Home Sharing] User {userId} left home {homeId} sharing.", request.UserId, request.HomeId);
        var home = await homeQueryRepository.GetHome(request.HomeId, cancellationToken);
        var recipients = home is null ? new[] { request.UserId } : [home.OwnerId, request.UserId];

        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = request.HomeId,
            Resource = HomeChangeResource.Sharings,
            ResourceId = homeSharing.Id,
            Change = HomeChangeKind.Deleted,
            TargetUserIds = recipients
        }, cancellationToken);
        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = request.HomeId,
            Resource = HomeChangeResource.Topology,
            Change = HomeChangeKind.Deleted,
            TargetUserIds = [request.UserId]
        }, cancellationToken);
        await messageBus.Publish(new HomeAccessRevokedEvent
        {
            HomeId = request.HomeId,
            UserId = request.UserId
        }, cancellationToken);
        return Result.Success();
    }
}
