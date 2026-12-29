using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Features.DeleteHome;

public class DeleteHomeHandler(
    TimeProvider timeProvider,
    IHomeAccessService accessService,
    IHomeQueryRepository queryRepository,
    IHomeCommandRepository repository,
    IPublishMessageBus messageBus,
    ILogger<DeleteHomeHandler> logger) : ICommandHandler<DeleteHomeCommand>
{
    public async Task<Result> Handle(DeleteHomeCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(request.UserId, request.HomeId, cancellationToken);

        if (!isOwner)
            return Result.Failure(isOwner.Errors);

        var home = await queryRepository.GetHomeWithSharedUsers(request.HomeId, cancellationToken);
        if (home is null)
            return Result.Failure(DeleteHomeErrors.HomeNotFound);

        var targetUserIds = home.HomeSharing.Select(sharing => sharing.UserId).Append(home.OwnerId).Distinct().ToArray();

        var result = await repository.RemoveHome(request.HomeId, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[UserId: {UserId}] [HomeId: {HomeId}] Failed to delete home.", request.UserId, request.HomeId);
            return Result.Failure(result.Errors);
        }

        logger.LogInformation("[UserId: {UserId}] [HomeId: {HomeId}] Home deleted successfully.", request.UserId, request.HomeId);

        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = request.HomeId,
            Resource = HomeChangeResource.Topology,
            Change = HomeChangeKind.Deleted,
            TargetUserIds = targetUserIds
        }, cancellationToken);
        await messageBus.Publish(new HomeAccessRevokedEvent
        {
            HomeId = request.HomeId,
            HomeDeleted = true
        }, cancellationToken);

        return Result.Success();
    }
}
