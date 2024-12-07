using MassTransit;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.CanDisplayHome;
using Senswave.Integration.Homes.CanManageHome;

namespace Senswave.Devices.Application.Devices.Services;

public class DeviceAccessService(
    IRequestClient<CanDisplayHomeRequest> displayHomeClient,
    IRequestClient<CanManageHomeRequest> manageHomeClient,
    IDeviceQueryRepository queryRepository) : IDeviceAccessService
{
    #region Errors

    private readonly Error UserHasNoAccess = Error.Failure("UserHasNoAccessToDevice");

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
        
        var isOverrided = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isOverrided)
        {
            var homeId = await queryRepository.GetHomeIdByDevice(deviceId, cancellationToken);

            if (homeId == Guid.Empty)
                return Result.Failure(UserHasNoAccess);

            return await CanDisplayHome(userId, homeId, cancellationToken);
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

        var isOverrided = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isOverrided)
        {
            var homeId = await queryRepository.GetHomeIdByDevice(deviceId, cancellationToken);

            if (homeId == Guid.Empty)
                return Result.Failure(UserHasNoAccess);

            return await CanDisplayHome(userId, homeId, cancellationToken);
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

        var isOverrided = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isOverrided)
        {
            var homeId = await queryRepository.GetHomeIdByDevice(deviceId, cancellationToken);

            if (homeId == Guid.Empty)
                return Result.Failure(UserHasNoAccess);

            return await CanManageHome(userId, homeId, cancellationToken);
        }

        var hasAccess = await queryRepository.HasManageAccessToDevice(userId, deviceId, cancellationToken);

        if (!hasAccess)
            return Result.Failure(UserHasNoAccess);

        return Result.Success();
    }
}
