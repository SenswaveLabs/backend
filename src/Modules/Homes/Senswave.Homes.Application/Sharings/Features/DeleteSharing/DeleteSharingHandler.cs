using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.Sharings.Repositories;
using Senswave.Integration.Devices.RemoveDeviceSharings;

namespace Senswave.Homes.Application.Sharings.Features.DeleteSharing;

public class DeleteSharingHandler(
    TimeProvider timeProvider,
    IHomeAccessService accessService,
    IRequestClient<RemoveDeviceSharingsRequest> removeDeviceSharingsClient,
    IHomeSharingCommandRepository repository,
    ILogger<DeleteSharingHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<DeleteSharingCommand, Guid>
{
    public async Task<Result<Guid>> Handle(DeleteSharingCommand request, CancellationToken cancellationToken)
    {
        var homeSharing = await repository.GetHomeSharing(request.HomeSharingId, cancellationToken);

        if (homeSharing == null)
        {
            logger.LogWarning("[HomeSharingId: {HomeSharingId}] Home sharing not found.", request.HomeSharingId);
            return Result<Guid>.Failure(DeleteSharingErrors.HomeSharingNotFound);
        }

        var isOwner = await accessService.IsOwner(
            request.UserId, homeSharing.HomeId, DeleteSharingErrors.HomeSharingNotFound, cancellationToken);

        if (!isOwner)
            return Result<Guid>.Failure(isOwner.Errors);

        var removeSharingsRequest = new RemoveDeviceSharingsRequest
        {
            UserId = homeSharing.UserId,
            HomeReferenceId = homeSharing.HomeId
        };

        var response = await removeDeviceSharingsClient.GetResponse<RemoveDeviceSharingsResponse>(removeSharingsRequest, cancellationToken);

        if (!response.Message.IsSuccess)
        {
            logger.LogError("[HomeSharingId: {HomeSharingId}] [FriendId: {FriendId}] Failed to remove device sharings of friend.", request.HomeSharingId, homeSharing.UserId);
            return Result<Guid>.Failure(DeleteSharingErrors.FailedToRemoveSharing);
        }

        var result = await repository.DeleteSharing(homeSharing, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[HomeSharingId: {HomeSharingId}] Failed to delete home sharing.", request.HomeSharingId);
            return Result<Guid>.Failure(result.Errors);
        }

        logger.LogInformation("[HomeSharingId: {HomeSharingId}] Home sharing deleted successfully.", request.HomeSharingId);
        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = homeSharing.HomeId,
            Resource = HomeChangeResource.Sharings,
            ResourceId = homeSharing.Id,
            Change = HomeChangeKind.Deleted,
            TargetUserIds = [request.UserId, homeSharing.UserId]
        }, cancellationToken);
        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = homeSharing.HomeId,
            Resource = HomeChangeResource.Topology,
            Change = HomeChangeKind.Deleted,
            TargetUserIds = [homeSharing.UserId]
        }, cancellationToken);
        await messageBus.Publish(new HomeAccessRevokedEvent
        {
            HomeId = homeSharing.HomeId,
            UserId = homeSharing.UserId
        }, cancellationToken);
        return Result<Guid>.Success(homeSharing.Id);
    }
}
