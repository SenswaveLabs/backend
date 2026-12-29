using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.HomeDetails;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public sealed class GetDevicesHandler(
    IDeviceAccessService accessService,
    IRequestClient<HomeDetailsRequest> homeDetailsClient,
    IDeviceQueryRepository devicesQueryRepository,
    ILogger<GetDevicesHandler> logger) : IQueryHandler<GetDevicesQuery, GetDevicesModel>
{
    public async Task<Result<GetDevicesModel>> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        var homeAccess = await accessService.GetHomeAccessLevel(request.UserId, request.HomeId, cancellationToken);

        if (!homeAccess.CanDisplay())
        {
            logger.LogWarning(
                "[UserId: {UserId}] [HomeId: {HomeId}] User cannot list devices for home.",
                request.UserId,
                request.HomeId);
            return Result<GetDevicesModel>.Failure(DeviceAccessErrors.HomeNotFound);
        }

        var response = await homeDetailsClient.GetResponse<HomeDetailsResponse>(
            new HomeDetailsRequest { HomeId = request.HomeId },
            cancellationToken);
        var home = response.Message.Home;

        if (home is null)
        {
            logger.LogWarning("[UserId: {UserId}] [HomeId: {HomeId}] Home not found.", request.UserId, request.HomeId);
            return Result<GetDevicesModel>.Failure(DeviceAccessErrors.HomeNotFound);
        }

        var totalCount = await devicesQueryRepository.CountDeviceSummaries([home.Id], request.RoomId, cancellationToken);
        var devices = await devicesQueryRepository.GetDeviceSummaries(
            [home.Id],
            request.RoomId,
            request.Page,
            request.Size,
            cancellationToken);

        var accessLevels = devices.Count == 0
            ? new Dictionary<Guid, AccessLevel>()
            : await accessService.GetAccessLevels(
                request.UserId,
                devices.Select(device => new DeviceAccessScope(device.Id, device.HomeOwnerId, homeAccess)).ToList(),
                cancellationToken);

        var homeModel = new DeviceListHomeModel { Id = home.Id, Name = home.Name, Icon = home.Icon };
        var items = devices.Select(device =>
        {
            var room = device.RoomId.HasValue
                ? home.Rooms.FirstOrDefault(candidate => candidate.Id == device.RoomId.Value)
                : null;

            return new DeviceListItemModel
            {
                Id = device.Id,
                Name = device.Name,
                Icon = device.Icon,
                CreatedAtUtc = device.CreatedAtUtc,
                UpdatedAtUtc = device.UpdatedAtUtc,
                Access = accessLevels[device.Id],
                Room = room is null ? null : new DeviceListRoomModel { Id = room.Id, Name = room.Name },
                Home = homeModel
            };
        }).ToList();

        logger.LogInformation(
            "[UserId: {UserId}] [HomeId: {HomeId}] [Count: {Count}] Retrieved lightweight devices.",
            request.UserId,
            request.HomeId,
            items.Count);

        return Result<GetDevicesModel>.Success(new GetDevicesModel
        {
            Items = items,
            Page = request.Page,
            PageSize = request.Size,
            TotalCount = totalCount,
            CanCreate = homeAccess.CanManage()
        });
    }
}
