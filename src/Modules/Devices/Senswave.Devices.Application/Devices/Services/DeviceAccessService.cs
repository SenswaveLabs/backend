using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Integration.Homes.HomeAccessLevel;
using Senswave.Integration.Homes.CanDisplayHome;
using Senswave.Integration.Homes.CanManageHome;

namespace Senswave.Devices.Application.Devices.Services;

public class DeviceAccessService(
    IRequestClient<CanDisplayHomeRequest> displayHomeClient,
    IRequestClient<CanManageHomeRequest> manageHomeClient,
    IRequestClient<HomeAccessLevelRequest> homeAccessLevelClient,
    IDeviceQueryRepository queryRepository,
    ILogger<DeviceAccessService> logger) : IDeviceAccessService
{
    private static readonly Error UserHasNoAccess = DeviceAccessErrors.NoAccess;

    public async Task<Result> IsOwner(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsDeviceOwner(userId, deviceId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[User: {UserId}] is the owner of device: {DeviceId}.", userId, deviceId);
            return Result.Success();
        }

        logger.LogWarning("[User: {UserId}] is not the owner of device: {DeviceId}.", userId, deviceId);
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
        {
            logger.LogInformation("[User: {UserId}] has access to display home: {HomeId}.", userId, homeId);
            return Result.Success();
        }

        logger.LogWarning("[User: {UserId}] has no access to display home: {HomeId}.", userId, homeId);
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
        {
            logger.LogInformation("[User: {UserId}] has access to manage home: {HomeId}.", userId, homeId);
            return Result.Success();
        }

        logger.LogWarning("[User: {UserId}] has no access to manage home: {HomeId}.", userId, homeId);
        return Result.Failure(UserHasNoAccess);
    }

    public async Task<Result> CanDisplay(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsDeviceOwner(userId, deviceId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[User: {UserId}] is the owner of device: {DeviceId}.", userId, deviceId);
            return Result.Success();
        }

        var isOverrided = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isOverrided)
        {
            var homeId = await queryRepository.GetHomeIdByDevice(deviceId, cancellationToken);

            if (homeId == Guid.Empty)
            {
                logger.LogWarning("[User: {UserId}] has no access to device: {DeviceId} because it is not assigned to any home.", userId, deviceId);
                return Result.Failure(UserHasNoAccess);
            }

            return await CanDisplayHome(userId, homeId, cancellationToken);
        }

        var hasAccess = await queryRepository.HasDisplayAccessToDevice(userId, deviceId, cancellationToken);

        if (!hasAccess)
        {
            logger.LogWarning("[User: {UserId}] has no access to display device: {DeviceId}.", userId, deviceId);
            return Result.Failure(UserHasNoAccess);
        }

        logger.LogInformation("[User: {UserId}] has access to display device: {DeviceId}.", userId, deviceId);
        return Result.Success();
    }

    public async Task<Result> CanAct(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsDeviceOwner(userId, deviceId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[User: {UserId}] is the owner of device: {DeviceId}.", userId, deviceId);
            return Result.Success();
        }

        var isOverrided = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isOverrided)
        {
            var homeId = await queryRepository.GetHomeIdByDevice(deviceId, cancellationToken);

            if (homeId == Guid.Empty)
            {
                logger.LogWarning("[User: {UserId}] has no access to device: {DeviceId} because it is not assigned to any home.", userId, deviceId);
                return Result.Failure(UserHasNoAccess);
            }

            return await CanDisplayHome(userId, homeId, cancellationToken);
        }

        var hasAccess = await queryRepository.HasActionAccessToDevice(userId, deviceId, cancellationToken);

        if (!hasAccess)
        {
            logger.LogWarning("[User: {UserId}] has no access to act on device: {DeviceId}.", userId, deviceId);
            return Result.Failure(UserHasNoAccess);
        }

        logger.LogInformation("[User: {UserId}] has access to act on device: {DeviceId}.", userId, deviceId);
        return Result.Success();
    }

    public async Task<Result> CanManage(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var isOwner = await queryRepository.IsDeviceOwner(userId, deviceId, cancellationToken);

        if (isOwner)
        {
            logger.LogInformation("[User: {UserId}] is the owner of device: {DeviceId}.", userId, deviceId);
            return Result.Success();
        }

        var isOverrided = await queryRepository.IsDeviceShared(userId, deviceId, cancellationToken);

        if (!isOverrided)
        {
            var homeId = await queryRepository.GetHomeIdByDevice(deviceId, cancellationToken);

            if (homeId == Guid.Empty)
            {
                logger.LogWarning("[User: {UserId}] has no access to device: {DeviceId} because it is not assigned to any home.", userId, deviceId);
                return Result.Failure(UserHasNoAccess);
            }

            return await CanManageHome(userId, homeId, cancellationToken);
        }

        var hasAccess = await queryRepository.HasManageAccessToDevice(userId, deviceId, cancellationToken);

        if (!hasAccess)
        {
            logger.LogWarning("[User: {UserId}] has no access to manage device: {DeviceId}.", userId, deviceId);
            return Result.Failure(UserHasNoAccess);
        }

        logger.LogInformation("[User: {UserId}] has access to manage device: {DeviceId}.", userId, deviceId);
        return Result.Success();
    }

    public async Task<AccessLevel> GetAccessLevel(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var device = await queryRepository.GetDeviceSummary(deviceId, cancellationToken);

        if (device is null || device.HomeId == Guid.Empty)
        {
            logger.LogWarning("[User: {UserId}] has no access to device: {DeviceId} because it does not exist or has no home.", userId, deviceId);
            return AccessLevel.None;
        }

        var homeAccess = device.HomeOwnerId == userId
            ? AccessLevel.Owner
            : await GetHomeAccessLevel(userId, device.HomeId, cancellationToken);

        var levels = await GetAccessLevels(
            userId,
            [new DeviceAccessScope(device.Id, device.HomeOwnerId, homeAccess)],
            cancellationToken);

        return levels[device.Id];
    }

    public async Task<AccessLevel> GetHomeAccessLevel(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var response = await homeAccessLevelClient.GetResponse<HomeAccessLevelResponse>(
            new HomeAccessLevelRequest { UserId = userId, HomeId = homeId },
            cancellationToken);

        logger.LogInformation("[User: {UserId}] has {Access} access to home: {HomeId}.", userId, response.Message.Access, homeId);
        return response.Message.Access;
    }

    public async Task<IReadOnlyDictionary<Guid, AccessLevel>> GetAccessLevels(
        Guid userId,
        IReadOnlyCollection<DeviceAccessScope> devices,
        CancellationToken cancellationToken)
    {
        var sharedDeviceIds = devices
            .Where(device => device.HomeOwnerId != userId)
            .Select(device => device.DeviceId)
            .ToList();

        var sharings = sharedDeviceIds.Count == 0
            ? []
            : await queryRepository.GetDeviceSharingsForUser(userId, sharedDeviceIds, cancellationToken);

        return devices.ToDictionary(
            device => device.DeviceId,
            device => Resolve(userId, device, sharings.TryGetValue(device.DeviceId, out var sharing) ? sharing : null));
    }

    /// <summary>
    /// Device access rules: the home owner owns the device; a device sharing overrides the home access;
    /// otherwise home managers manage the device and anyone who can display the home can act on it.
    /// </summary>
    private static AccessLevel Resolve(Guid userId, DeviceAccessScope device, DeviceSharingType? sharing)
    {
        if (device.HomeOwnerId == userId)
            return AccessLevel.Owner;

        if (device.HomeAccess == AccessLevel.None)
            return AccessLevel.None;

        return sharing switch
        {
            DeviceSharingType.Manage => AccessLevel.Manage,
            DeviceSharingType.Action => AccessLevel.Act,
            DeviceSharingType.Display => AccessLevel.Display,
            not null => AccessLevel.None,
            null when device.HomeAccess.CanManage() => AccessLevel.Manage,
            null => AccessLevel.Act
        };
    }
}
