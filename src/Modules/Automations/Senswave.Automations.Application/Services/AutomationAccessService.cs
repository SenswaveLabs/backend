using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.ActionAccessToOperations;
using Senswave.Integration.Homes.CanDisplayHome;
using Senswave.Integration.Homes.CanManageHome;

namespace Senswave.Automations.Application.Services;

public class AutomationAccessService(
    IRequestClient<CanDisplayHomeRequest> displayHomeClient,
    IRequestClient<CanManageHomeRequest> manageHomeClient,
    IRequestClient<ActionAccessToOperationsRequest> operationAccessClient) : IAutomationAccessService
{
    public bool IsOwner(HomeReference homeReference, Guid userId)
    {
        return homeReference.OwnerId == userId;
    }

    public async Task<Result> CanDisplayHome(HomeReference homeReference, Guid userId, CancellationToken cancellationToken)
    {
        if (IsOwner(homeReference, userId))
            return Result.Success();

        return await CanDisplayHome(homeReference.HomeId, userId, AutomationAccessErrors.AutomationNotFound, cancellationToken);
    }

    public async Task<Result> CanDisplayHome(Guid homeId, Guid userId, Error notFound, CancellationToken cancellationToken)
    {
        var request = new CanDisplayHomeRequest
        {
            UserId = userId,
            HomeId = homeId
        };

        var result = await displayHomeClient.GetResponse<CanDisplayHomeResponse>(request, cancellationToken);

        if (result.Message.IsSuccess)
            return Result.Success();

        return Result.Failure(notFound);
    }

    public Task<Result> CanManageHome(HomeReference homeReference, Guid userId, CancellationToken cancellationToken)
        => CanManageHome(homeReference, userId, AutomationAccessErrors.AutomationNotFound, cancellationToken);

    public async Task<Result> CanManageHome(HomeReference homeReference, Guid userId, Error notFound, CancellationToken cancellationToken)
    {
        if (IsOwner(homeReference, userId))
            return Result.Success();

        var request = new CanManageHomeRequest
        {
            UserId = userId,
            HomeId = homeReference.HomeId
        };

        var result = await manageHomeClient.GetResponse<CanManageHomeResponse>(request, cancellationToken);

        if (result.Message.IsSuccess)
            return Result.Success();

        var canDisplay = await CanDisplayHome(homeReference, userId, cancellationToken);

        return Result.Failure(canDisplay.IsSuccess ? AutomationAccessErrors.AccessDenied : notFound);
    }

    public async Task<Result> CanActDevices(Guid homeId, IList<Guid> operationIds, Guid userId, CancellationToken cancellationToken)
    {
        var request = new ActionAccessToOperationsRequest
        {
            HomeId = homeId,
            UserId = userId,
            OperationIds = operationIds.ToHashSet()
        };

        var access = await operationAccessClient.GetResponse<ActionAccessToOperationsResponse>(request, cancellationToken);

        if (access.Message.IsSuccess)
            return Result.Success();

        return Result.Failure(access.Message.Error.Type == ErrorType.NotFound
            ? AutomationValueErrors.OperationNotFound
            : AutomationAccessErrors.AccessDenied);
    }
}
