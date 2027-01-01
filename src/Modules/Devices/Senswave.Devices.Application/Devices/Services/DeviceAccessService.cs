using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Integration.Homes.HomeAccessLevel;

namespace Senswave.Devices.Application.Devices.Services;

public class DeviceAccessService(
    IRequestClient<HomeAccessLevelRequest> homeAccessLevelClient,
    IDeviceQueryRepository queryRepository,
    ILogger<DeviceAccessService> logger) : IDeviceAccessService
{
    public async Task<Result> CanDisplayHome(Guid userId, Guid homeId, CancellationToken cancellationToken)
        => Check(await GetHomeAccessLevel(userId, homeId, cancellationToken), AccessLevel.Display, DeviceAccessErrors.HomeNotFound);

    public Task<Result> CanManageHome(Guid userId, Guid homeId, CancellationToken cancellationToken)
        => CanManageHome(userId, homeId, DeviceAccessErrors.HomeNotFound, cancellationToken);

    public async Task<Result> CanManageHome(Guid userId, Guid homeId, Error notFound, CancellationToken cancellationToken)
        => Check(await GetHomeAccessLevel(userId, homeId, cancellationToken), AccessLevel.Manage, notFound);

    public Task<Result> CanDisplay(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => CanDisplay(userId, deviceId, DeviceAccessErrors.DeviceNotFound, cancellationToken);

    public async Task<Result> CanDisplay(Guid userId, Guid deviceId, Error notFound, CancellationToken cancellationToken)
        => Check(await GetAccessLevel(userId, deviceId, cancellationToken), AccessLevel.Display, notFound);

    public Task<Result> CanAct(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => CanAct(userId, deviceId, DeviceAccessErrors.DeviceNotFound, cancellationToken);

    public async Task<Result> CanAct(Guid userId, Guid deviceId, Error notFound, CancellationToken cancellationToken)
        => Check(await GetAccessLevel(userId, deviceId, cancellationToken), AccessLevel.Act, notFound);

    public Task<Result> CanManage(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => CanManage(userId, deviceId, DeviceAccessErrors.DeviceNotFound, cancellationToken);

    public async Task<Result> CanManage(Guid userId, Guid deviceId, Error notFound, CancellationToken cancellationToken)
        => Check(await GetAccessLevel(userId, deviceId, cancellationToken), AccessLevel.Manage, notFound);

    public Task<Result> IsOwner(Guid userId, Guid deviceId, CancellationToken cancellationToken)
        => IsOwner(userId, deviceId, DeviceAccessErrors.DeviceNotFound, cancellationToken);

    public async Task<Result> IsOwner(Guid userId, Guid deviceId, Error notFound, CancellationToken cancellationToken)
        => Check(await GetAccessLevel(userId, deviceId, cancellationToken), AccessLevel.Owner, notFound);

    public async Task<AccessLevel> GetAccessLevel(Guid userId, Guid deviceId, CancellationToken cancellationToken)
    {
        var device = await queryRepository.GetDeviceSummary(deviceId, cancellationToken);

        if (device is null || device.HomeId == Guid.Empty)
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] User has no access to device because it does not exist or has no home.", userId, deviceId);
            return AccessLevel.None;
        }

        var homeAccess = device.HomeOwnerId == userId
            ? AccessLevel.Owner
            : await GetHomeAccessLevel(userId, device.HomeId, cancellationToken);

        var levels = await GetAccessLevels(
            userId,
            [new DeviceAccessScope(device.Id, device.HomeOwnerId, homeAccess)],
            cancellationToken);

        logger.LogInformation("[UserId: {UserId}] [Access: {Access}] [DeviceId: {DeviceId}] Resolved access of user to device.", userId, levels[device.Id], deviceId);
        return levels[device.Id];
    }

    public async Task<AccessLevel> GetHomeAccessLevel(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var response = await homeAccessLevelClient.GetResponse<HomeAccessLevelResponse>(
            new HomeAccessLevelRequest { UserId = userId, HomeId = homeId },
            cancellationToken);

        logger.LogInformation("[UserId: {UserId}] [Access: {Access}] [HomeId: {HomeId}] Resolved access of user to home.", userId, response.Message.Access, homeId);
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

    private static Result Check(AccessLevel access, AccessLevel required, Error notFound)
    {
        if (access >= required)
            return Result.Success();

        return Result.Failure(access.CanDisplay() ? DeviceAccessErrors.AccessDenied : notFound);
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
