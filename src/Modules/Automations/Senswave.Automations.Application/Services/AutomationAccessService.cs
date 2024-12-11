using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.OperationAccess;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Homes.IsHomeOwner;

namespace Senswave.Automations.Application.Services;

public class AutomationAccessService(
    IRequestClient<IsHomeOwnerRequest> isHomeOwnerRequestClient,
    IRequestClient<HomeAccessRequest> homeAccessClient,
    IRequestClient<OperationAccessRequest> operationAccessClient) 
    : IAutomationAccessService
{
    
    private static readonly string DisplayHomeAccess = "Display";
    private static readonly string ManageHomeAccess = "Manage";
    private static readonly string ActDeviceAccess = "Action";
    
    public async Task<Result> IsOwner(Guid homeId, Guid userId, CancellationToken cancellationToken)
    {
        var ownership = await isHomeOwnerRequestClient.GetResponse<IsHomeOwnerResponse>(
            new IsHomeOwnerRequest
            {
                HomeId = homeId,
                UserId = userId
            });

        if (ownership.Message.IsSuccess)
            return Result.Success();

        return Result.Failure([]);
    }

    public async Task<Result> CanDisplay(Guid homeId, Guid userId, CancellationToken cancellationToken)
    {
        return await UserAccessToHome(homeId, userId, DisplayHomeAccess, cancellationToken);
    }

    public async Task<Result> CanManage(Guid homeId, Guid userId, CancellationToken cancellationToken)
    {
        return await UserAccessToHome(homeId, userId, ManageHomeAccess, cancellationToken);
    }

    public async Task<Result> CanActDevices(IList<Guid> operationIds, Guid userId, CancellationToken cancellationToken)
    {
        var access = await operationAccessClient.GetResponse<OperationAccessResponse>(
            new OperationAccessRequest
            {
                OperationIds = operationIds.ToHashSet(),
                UserId = userId,
                PrivilegeType = ActDeviceAccess
            }, cancellationToken);

        var response = Result.Failure([]);

        if (access.Message.IsSuccess)
            response = Result.Success();

        return response;
    }
    
    private async Task<Result> UserAccessToHome(Guid homeId, Guid userId, string shareType,
        CancellationToken cancellationToken)
    {
        var access = await homeAccessClient.GetResponse<HomeAccessResponse>(
            new HomeAccessRequest
            {
                HomeId = homeId,
                UserId = userId,
                SharingType = shareType
            }, cancellationToken);

        var response = Result.Failure([]);

        if (access.Message.IsSuccess)
            response = Result.Success();
        
        return response;
    }
}