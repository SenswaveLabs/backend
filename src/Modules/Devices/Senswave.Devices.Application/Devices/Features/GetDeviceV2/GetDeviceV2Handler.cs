using Senswave.Devices.Application.Devices.Features.GetDevice;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.HomeDetails;

namespace Senswave.Devices.Application.Devices.Features.GetDeviceV2;

public class GetDeviceV2Handler(
    IDeviceAccessService accessService,
    IDeviceQueryRepository repository,
    IRequestClient<HomeDetailsRequest> homeDetailsClient,
    ILogger<GetDeviceV2Handler> logger)
    : IQueryHandler<GetDeviceV2Query, DeviceV2Model>
{
    public async Task<Result<DeviceV2Model>> Handle(GetDeviceV2Query request, CancellationToken cancellationToken)
    {
        var access = await accessService.GetAccessLevel(request.UserId, request.DeviceId, cancellationToken);

        if (!access.CanDisplay())
        {
            logger.LogWarning("[UserId: {UserId}][DeviceId: {DeviceId}] User has no access to device.", request.UserId, request.DeviceId);
            return Result<DeviceV2Model>.Failure(GetDeviceErrors.NoAccess);
        }

        var device = await repository.GetDeviceSummary(request.DeviceId, cancellationToken);

        if (device is null)
        {
            logger.LogWarning("[UserId: {UserId}][DeviceId: {DeviceId}] Device not found.", request.UserId, request.DeviceId);
            return Result<DeviceV2Model>.Failure(GetDeviceErrors.NoAccess);
        }

        var deviceWithTile = await repository.GetDevice(request.DeviceId, cancellationToken);

        if (deviceWithTile is null)
        {
            logger.LogWarning("[UserId: {UserId}][DeviceId: {DeviceId}] Device not found.", request.UserId, request.DeviceId);
            return Result<DeviceV2Model>.Failure(GetDeviceErrors.NoAccess);
        }

        var homeAccess = access.IsOwner()
            ? AccessLevel.Owner
            : await accessService.GetHomeAccessLevel(request.UserId, device.HomeId, cancellationToken);

        var homeResponse = await homeDetailsClient.GetResponse<HomeDetailsResponse>(
            new HomeDetailsRequest { HomeId = device.HomeId },
            cancellationToken);
        var home = homeResponse.Message.Home;

        if (home is null)
        {
            logger.LogWarning(
                "[UserId: {UserId}][DeviceId: {DeviceId}][HomeId: {HomeId}] Device home not found.",
                request.UserId,
                request.DeviceId,
                device.HomeId);
            return Result<DeviceV2Model>.Failure(GetDeviceErrors.NoAccess);
        }

        var room = device.RoomId.HasValue
            ? home.Rooms.FirstOrDefault(item => item.Id == device.RoomId.Value)
            : null;

        var model = new DeviceV2Model
        {
            Id = device.Id,
            Name = device.Name,
            Icon = device.Icon,
            Room = room is null ? null : new DeviceRoomV2Model { Id = room.Id, Name = room.Name },
            Home = new DeviceHomeV2Model
            {
                Id = home.Id,
                Name = home.Name,
                Icon = home.Icon,
                Access = homeAccess
            },
            Tile = deviceWithTile.Tile,
            Presence = deviceWithTile.Presence,
            CreatedAtUtc = device.CreatedAtUtc,
            UpdatedAtUtc = device.UpdatedAtUtc,
            Access = access
        };

        logger.LogInformation("[UserId: {UserId}][DeviceId: {DeviceId}] Device retrieved successfully (v2).", request.UserId, request.DeviceId);
        return Result<DeviceV2Model>.Success(model);
    }
}
