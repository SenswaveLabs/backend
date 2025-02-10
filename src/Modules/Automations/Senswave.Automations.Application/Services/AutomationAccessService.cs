using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.ActionAccessToOperations;
using Senswave.Integration.Homes.CanDisplayHome;
using Senswave.Integration.Homes.CanManageHome;
using Senswave.Integration.Homes.IsHomeOwner;

namespace Senswave.Automations.Application.Services;

public class AutomationAccessService(
    IRequestClient<IsHomeOwnerRequest> isHomeOwnerRequestClient,
    IRequestClient<CanDisplayHomeRequest> displayHomeClient,
    IRequestClient<CanManageHomeRequest> manageHomeClient,
    IRequestClient<ActionAccessToOperationsRequest> operationAccessClient) : IAutomationAccessService
{
    #region Error

    private static readonly Error AccessDenied = Error.Failure("AccessDenied", "Access denied or element not found.");

    #endregion
    
    public async Task<Result> IsOwner(Guid homeId, Guid userId, CancellationToken cancellationToken)
    {
        var request = new IsHomeOwnerRequest
        {
            HomeId = homeId,
            UserId = userId
        };

        var ownership = await isHomeOwnerRequestClient.GetResponse<IsHomeOwnerResponse>(request, cancellationToken);

        if (ownership.Message.IsSuccess)
            return Result.Success();

        return Result.Failure(AccessDenied);
    }

    public async Task<Result> CanDisplayHome(Guid homeId, Guid userId, CancellationToken cancellationToken)
    {
        var request = new CanDisplayHomeRequest
        {
            UserId = userId,
            HomeId = homeId
        };

        var result = await displayHomeClient.GetResponse<CanDisplayHomeResponse>(request, cancellationToken);

        if (result.Message.IsSuccess)
            return Result.Success();

        return Result.Failure(AccessDenied);
    }

    public async Task<Result> CanManageHome(Guid homeId, Guid userId, CancellationToken cancellationToken)
    {
        var request = new CanManageHomeRequest
        {
            UserId = userId,
            HomeId = homeId
        };

        var result = await manageHomeClient.GetResponse<CanManageHomeResponse>(request, cancellationToken);

        if (result.Message.IsSuccess)
            return Result.Success();

        return Result.Failure(AccessDenied);
    }

    public async Task<Result> CanActDevices(IList<Guid> operationIds, Guid userId, CancellationToken cancellationToken)
    {
        var request = new ActionAccessToOperationsRequest
        {
            UserId = userId,
            OperationIds = operationIds.ToHashSet()
        };

        var access = await operationAccessClient.GetResponse<ActionAccessToOperationsResponse>(request, cancellationToken);

        if (access.Message.IsSuccess)
            return Result.Success();

        return Result.Failure(AccessDenied);
    }
}