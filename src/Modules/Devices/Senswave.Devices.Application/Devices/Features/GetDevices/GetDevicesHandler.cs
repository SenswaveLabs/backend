using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.AccessibleHomes;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public sealed class GetDevicesHandler(
    IRequestClient<AccessibleHomesRequest> accessibleHomesClient,
    IDeviceAccessService accessService,
    IDeviceQueryRepository devicesQueryRepository,
    ILogger<GetDevicesHandler> logger) : IQueryHandler<GetDevicesQuery, GetDevicesModel>
{
    public async Task<Result<GetDevicesModel>> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        var response = await accessibleHomesClient.GetResponse<AccessibleHomesResponse>(
            new AccessibleHomesRequest { UserId = request.UserId, HomeId = request.HomeId },
            cancellationToken);
        var accessibleHomes = response.Message.Items;

        if (request.HomeId.HasValue && accessibleHomes.Count == 0)
        {
            logger.LogWarning(
                "[UserId: {UserId}][HomeId: {HomeId}] User cannot list devices for home.",
                request.UserId,
                request.HomeId);
            return Result<GetDevicesModel>.Failure(GetDevicesErrors.NoAccess);
        }

        var homesById = accessibleHomes.ToDictionary(home => home.Id);
        var homeIds = homesById.Keys.ToList();
        var canCreate = accessibleHomes.Any(home => home.CanManage);

        if (homeIds.Count == 0)
        {
            return Result<GetDevicesModel>.Success(CreateEmptyPage(request, canCreate));
        }

        var totalCount = await devicesQueryRepository.CountDeviceSummaries(homeIds, request.RoomId, cancellationToken);
        var devices = await devicesQueryRepository.GetDeviceSummaries(
            homeIds,
            request.RoomId,
            request.Page,
            request.Size,
            cancellationToken);

        if (devices.Count == 0)
        {
            return Result<GetDevicesModel>.Success(CreateEmptyPage(request, canCreate, totalCount));
        }

        var accessLevels = await accessService.GetAccessLevels(
            request.UserId,
            devices.Select(device => new DeviceAccessScope(
                device.Id,
                device.HomeOwnerId,
                homesById[device.HomeId].ToAccessLevel())).ToList(),
            cancellationToken);

        var items = devices.Select(device =>
        {
            var home = homesById[device.HomeId];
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
                Home = new DeviceListHomeModel { Id = home.Id, Name = home.Name, Icon = home.Icon }
            };
        }).ToList();

        logger.LogInformation(
            "[UserId: {UserId}][HomeId: {HomeId}] Retrieved {Count} lightweight devices.",
            request.UserId,
            request.HomeId,
            items.Count);

        return Result<GetDevicesModel>.Success(new GetDevicesModel
        {
            Items = items,
            Page = request.Page,
            PageSize = request.Size,
            TotalCount = totalCount,
            CanCreate = canCreate
        });
    }

    private static GetDevicesModel CreateEmptyPage(GetDevicesQuery request, bool canCreate, int totalCount = 0) => new()
    {
        Items = [],
        Page = request.Page,
        PageSize = request.Size,
        TotalCount = totalCount,
        CanCreate = canCreate
    };
}
