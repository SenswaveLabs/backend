using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Integration.Homes.CanDisplayHome;
using Senswave.Integration.Homes.CanManageHome;
using Senswave.Integration.Homes.HomeAccess;

namespace Senswave.Devices.Application.Devices.Services;

public class DeviceAccessService(
    IRequestClient<CanDisplayHomeRequest> displayHomeClient,
    IRequestClient<CanManageHomeRequest> manageHomeClient,
    IDeviceQueryRepository queryRepository,
    IDeviceCommandRepository commandRepository,
    ILogger<DeviceAccessService> logger) : IDeviceAccessService
{
    #region Errors

    private readonly Error UserHasNoAccess = Error.Failure("UserHasNoAccess");

    #endregion

    public async Task<Result> IsOwner(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsDeviceOwner(userId, deviceId, cancellationToken);

        if (isOwner)
            return Result.Success();

        return Result.Failure(UserHasNoAccess);
    }

    public async Task<Result> CanDisplayHome(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var request = new CanDisplayHomeRequest
        {
            UserId = userId,
            HomeId = homeId
        };

        var result = await displayHomeClient.GetResponse<CanDisplayHomeResponse>(request, cancellationToken);

        if (result.Message.IsSuccess)
            return Result.Success();

        return Result.Failure(UserHasNoAccess);
    }

    public async Task<Result> CanManageHome(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var request = new CanManageHomeRequest
        {
            UserId = userId,
            HomeId = homeId
        };

        var result = await manageHomeClient.GetResponse<CanManageHomeResponse>(request, cancellationToken);

        if (result.Message.IsSuccess)
            return Result.Success();

        return Result.Failure(UserHasNoAccess);
    }

    public async Task<Result> CanDisplay(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsDeviceOwner(userId, deviceId, cancellationToken);
         
        if (isOwner)
            return Result.Success();
        
        var isShared = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isShared)
        {
            await SynchronizeAccess(userId, deviceId, cancellationToken);
        }

        var hasAccess = await queryRepository.HasDisplayAccessToDevice(userId, deviceId, cancellationToken);

        if (!hasAccess)
            return Result.Failure(UserHasNoAccess);

        return Result.Success();
    }

    public async Task<Result> CanAct(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsDeviceOwner(userId, deviceId, cancellationToken);

        if (isOwner)
            return Result.Success();

        var isShared = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isShared)
        {
            await SynchronizeAccess(userId, deviceId, cancellationToken);
        }

        var hasAccess = await queryRepository.HasActionAccessToDevice(userId, deviceId, cancellationToken);

        if (!hasAccess)
            return Result.Failure(UserHasNoAccess);

        return Result.Success();
    }

    public async Task<Result> CanManage(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsDeviceOwner(userId, deviceId, cancellationToken);

        if (isOwner)
            return Result.Success();

        var isShared = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isShared)
        {
            await SynchronizeAccess(userId, deviceId, cancellationToken);
        }

        var hasAccess = await queryRepository.HasManageAccessToDevice(userId, deviceId, cancellationToken);

        if (!hasAccess)
            return Result.Failure(UserHasNoAccess);

        return Result.Success();
    }

    #region Privates

    private async Task SynchronizeAccess(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        try
        {
            var homeId = await queryRepository.GetHomeIdByDevice(deviceId, cancellationToken);

            if (homeId == Guid.Empty)
                return;

            var manageRequest = new CanManageHomeRequest
            {
                UserId = userId,
                HomeId = homeId
            };

            var manageResult = await manageHomeClient.GetResponse<CanManageHomeResponse>(manageRequest, cancellationToken);

            if (manageResult.Message.IsSuccess)
            {
                await commandRepository.CreateDeviceSharing(userId, deviceId, DeviceSharingType.Manage, cancellationToken);
                return;
            }

            var displayRequest = new CanDisplayHomeRequest
            {
                UserId = userId,
                HomeId = homeId
            };

            var displayResult = await displayHomeClient.GetResponse<CanDisplayHomeResponse>(displayRequest, cancellationToken);

            if (displayResult.Message.IsSuccess)
                await commandRepository.CreateDeviceSharing(userId, deviceId, DeviceSharingType.Action, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Device: {deviceId}][User: {userId}] Failed to sync access device access.", deviceId, userId);
        }
    }

    #endregion
}
