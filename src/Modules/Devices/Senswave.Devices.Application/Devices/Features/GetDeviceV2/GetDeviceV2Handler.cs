using Senswave.Devices.Application.Devices.Features.GetDevice;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.AccessibleHomes;

namespace Senswave.Devices.Application.Devices.Features.GetDeviceV2;

public class GetDeviceV2Handler(
    IDeviceAccessService accessService,
    IDeviceQueryRepository repository,
    IRequestClient<AccessibleHomesRequest> accessibleHomesClient,
    ILogger<GetDeviceV2Handler> logger)
    : IQueryHandler<GetDeviceV2Query, DeviceV2Model>
{
    public async Task<Result<DeviceV2Model>> Handle(GetDeviceV2Query request, CancellationToken cancellationToken)
    {
        var device = await repository.GetDeviceSummary(request.DeviceId, cancellationToken);

        if (device is null || device.HomeId == Guid.Empty)
        {
            logger.LogWarning("[UserId: {UserId}][DeviceId: {DeviceId}] Device not found or has no home.", request.UserId, request.DeviceId);
            return Result<DeviceV2Model>.Failure(GetDeviceErrors.NoAccess);
        }

        var accessibleHomesResponse = await accessibleHomesClient.GetResponse<AccessibleHomesResponse>(
            new AccessibleHomesRequest { UserId = request.UserId, HomeId = device.HomeId },
            cancellationToken);
        var home = accessibleHomesResponse.Message.Items.SingleOrDefault();

        if (home is null)
        {
            logger.LogWarning(
                "[UserId: {UserId}][DeviceId: {DeviceId}][HomeId: {HomeId}] Device home is not accessible.",
                request.UserId,
                request.DeviceId,
                device.HomeId);
            return Result<DeviceV2Model>.Failure(GetDeviceErrors.NoAccess);
        }

        var homeAccess = home.ToAccessLevel();
        var accessLevels = await accessService.GetAccessLevels(
            request.UserId,
            [new DeviceAccessScope(device.Id, device.HomeOwnerId, homeAccess)],
            cancellationToken);
        var access = accessLevels[device.Id];

        if (!access.CanDisplay())
        {
            logger.LogWarning("[UserId: {UserId}][DeviceId: {DeviceId}] User has no access to device.", request.UserId, request.DeviceId);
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
            CreatedAtUtc = device.CreatedAtUtc,
            UpdatedAtUtc = device.UpdatedAtUtc,
            Access = access
        };

        logger.LogInformation("[UserId: {UserId}][DeviceId: {DeviceId}] Device retrieved successfully (v2).", request.UserId, request.DeviceId);
        return Result<DeviceV2Model>.Success(model);
    }
}
