using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Integration.Automations.RemoveHomeAutomations;
using Senswave.Integration.Devices.RemoveHomeDevices;

namespace Senswave.Homes.Application.Homes.Features.DeleteHome;

public class DeleteHomeHandler(
    TimeProvider timeProvider,
    IHomeAccessService accessService,
    IHomeQueryRepository queryRepository,
    IHomeCommandRepository repository,
    IRequestClient<RemoveHomeAutomationsRequest> removeAutomationsClient,
    IRequestClient<RemoveHomeDevicesRequest> removeDevicesClient,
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

        var automationsResponse = await removeAutomationsClient.GetResponse<RemoveHomeAutomationsResponse>(
            new RemoveHomeAutomationsRequest { HomeId = request.HomeId }, cancellationToken);

        if (automationsResponse.Message.IsFailure)
        {
            logger.LogError("[HomeId: {HomeId}] Failed to delete automations of the home.", request.HomeId);
            return Result.Failure(automationsResponse.Message.Error);
        }

        var devicesResponse = await removeDevicesClient.GetResponse<RemoveHomeDevicesResponse>(
            new RemoveHomeDevicesRequest { HomeId = request.HomeId }, cancellationToken);

        if (devicesResponse.Message.IsFailure)
        {
            logger.LogError("[HomeId: {HomeId}] Failed to delete devices of the home.", request.HomeId);
            return Result.Failure(devicesResponse.Message.Error);
        }

        var result = await repository.RemoveHome(request.HomeId, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[HomeId: {HomeId}] Failed to delete home.", request.HomeId);
            return Result.Failure(result.Errors);
        }

        logger.LogInformation("[HomeId: {HomeId}] Home deleted successfully.", request.HomeId);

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
