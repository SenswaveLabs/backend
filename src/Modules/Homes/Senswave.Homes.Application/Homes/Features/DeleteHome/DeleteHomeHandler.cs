using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Integration.Automations.Remove;
using Senswave.Integration.Devices.Remove;

namespace Senswave.Homes.Application.Homes.Features.DeleteHome;

public class DeleteHomeHandler(
    IHomeAccessService accessService,
    IHomeQueryRepository queryRepository,
    IHomeCommandRepository repository,
    IRequestClient<HomeAutomationsRemoveRequest> automationsClient,
    IRequestClient<HomeDevicesRemoveRequest> devicesClient,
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

        // Children go first, and the home stays until both are gone, so a failed delete can be retried.
        var automationsRemoved = await RemoveAutomations(request, cancellationToken);

        if (automationsRemoved.IsFailure)
            return automationsRemoved;

        var devicesRemoved = await RemoveDevices(request, cancellationToken);

        if (devicesRemoved.IsFailure)
            return devicesRemoved;

        var result = await repository.RemoveHome(request.HomeId, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[User: {UserId}] [Home: {HomeId}] Failed to delete home.", request.UserId, request.HomeId);
            return Result.Failure(result.Errors);
        }

        logger.LogInformation("[User: {UserId}] [Home: {HomeId}] Home deleted successfully.", request.UserId, request.HomeId);

        await messageBus.Publish(new HomeChangedEvent
        {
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

    private async Task<Result> RemoveAutomations(DeleteHomeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await automationsClient.GetResponse<HomeAutomationsRemoveResponse>(
                new HomeAutomationsRemoveRequest { HomeId = request.HomeId },
                cancellationToken);

            if (response.Message.IsSuccess)
                return Result.Success();

            logger.LogError("[User: {UserId}] [Home: {HomeId}] Automations of the home were not deleted.", request.UserId, request.HomeId);
            return Result.Failure(DeleteHomeErrors.AutomationsRemoveFailed);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[User: {UserId}] [Home: {HomeId}] Error while deleting automations of the home.", request.UserId, request.HomeId);
            return Result.Failure(DeleteHomeErrors.AutomationsRemoveFailed);
        }
    }

    private async Task<Result> RemoveDevices(DeleteHomeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await devicesClient.GetResponse<HomeDevicesRemoveResponse>(
                new HomeDevicesRemoveRequest { HomeId = request.HomeId },
                cancellationToken);

            if (response.Message.IsSuccess)
                return Result.Success();

            logger.LogError("[User: {UserId}] [Home: {HomeId}] Devices of the home were not deleted.", request.UserId, request.HomeId);
            return Result.Failure(DeleteHomeErrors.DevicesRemoveFailed);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[User: {UserId}] [Home: {HomeId}] Error while deleting devices of the home.", request.UserId, request.HomeId);
            return Result.Failure(DeleteHomeErrors.DevicesRemoveFailed);
        }
    }
}
