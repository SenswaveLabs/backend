using Senswave.Devices.Application.Devices.Features.DisplayDevices;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.HomeDetails;

namespace Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;

public sealed class DisplayDevicesV2Handler(
    IDeviceAccessService accessService,
    IRequestClient<HomeDetailsRequest> homeDetailsClient,
    IDeviceQueryRepository devicesQueryRepository,
    IDeviceService interpreter,
    ILogger<DisplayDevicesV2Handler> logger) : IQueryHandler<DisplayDevicesV2Query, DisplayDevicesV2Model>
{
    public async Task<Result<DisplayDevicesV2Model>> Handle(DisplayDevicesV2Query request, CancellationToken cancellationToken)
    {
        var homeAccess = await accessService.GetHomeAccessLevel(request.UserId, request.HomeReferenceId, cancellationToken);

        if (!homeAccess.CanDisplay())
        {
            logger.LogWarning("[User: {UserId}][HomeReferenceId: {HomeReferenceId}] User can not get devices for home.",
                request.UserId,
                request.HomeReferenceId);

            return Result<DisplayDevicesV2Model>.Failure(DisplayDevicesErrors.NoAccess);
        }

        var homeResponse = await homeDetailsClient.GetResponse<HomeDetailsResponse>(
            new HomeDetailsRequest { HomeId = request.HomeReferenceId },
            cancellationToken);
        var home = homeResponse.Message.Home;

        if (home is null)
        {
            logger.LogWarning("[User: {UserId}][HomeReferenceId: {HomeReferenceId}] Home not found.", request.UserId, request.HomeReferenceId);
            return Result<DisplayDevicesV2Model>.Failure(DisplayDevicesErrors.NoAccess);
        }

        var totalCount = await devicesQueryRepository.CountDevicesForHomesV2([home.Id], request.RoomId, cancellationToken);
        var devices = await devicesQueryRepository.GetDevicesV2([home.Id], request.RoomId, request.Page, request.Size, cancellationToken);

        if (devices.Count == 0)
        {
            logger.LogInformation("[UserId: {UserId}][HomeReferenceId: {HomeReferenceId}] Home has no devices (or matching filter).",
                request.UserId,
                request.HomeReferenceId);

            return Result<DisplayDevicesV2Model>.Success(new DisplayDevicesV2Model
            {
                Items = [],
                Page = request.Page,
                PageSize = request.Size,
                TotalCount = totalCount,
                CanCreate = homeAccess.CanManage()
            });
        }

        var accessLevels = await accessService.GetAccessLevels(
            request.UserId,
            devices.Select(device => new DeviceAccessScope(device.Id, device.HomeReference!.OwnerId, homeAccess)).ToList(),
            cancellationToken);

        var items = new List<DisplayDeviceItemV2Model>();

        foreach (var device in devices)
        {
            var result = await interpreter.Interpret(device);
            if (result.IsFailure)
            {
                logger.LogError("[UserId: {UserId}][HomeReferenceId: {HomeReferenceId}] Failed to interpret device with id {DeviceId}. Errors: {Errors}",
                    request.UserId,
                    request.HomeReferenceId,
                    device.Id,
                    result.Errors);

                items.Add(ToUnreadableItem(device, home, accessLevels[device.Id], result.Errors.FirstOrDefault()));
                continue;
            }

            var displayModel = result.Data;
            items.Add(new DisplayDeviceItemV2Model
            {
                Id = displayModel.Id,
                HomeId = home.Id,
                HomeName = home.Name,
                RoomId = displayModel.RoomId,
                Name = displayModel.Name,
                Icon = displayModel.Icon,
                Tile = displayModel.Tile,
                Presence = displayModel.Presence,
                CreatedAtUtc = displayModel.CreatedAtUtc,
                UpdatedAtUtc = displayModel.UpdatedAtUtc,
                Access = accessLevels[device.Id],
                Error = displayModel.Error is null ? null : DisplayDevicesV2Errors.DeviceParsingFailed(displayModel.Error)
            });
        }

        logger.LogInformation("[UserId: {UserId}][HomeReferenceId: {HomeReferenceId}] Successfully retrieved {Count} devices (v2).",
            request.UserId,
            request.HomeReferenceId,
            items.Count);

        return Result<DisplayDevicesV2Model>.Success(new DisplayDevicesV2Model
        {
            Items = items,
            Page = request.Page,
            PageSize = request.Size,
            TotalCount = totalCount,
            CanCreate = homeAccess.CanManage()
        });
    }

    private static DisplayDeviceItemV2Model ToUnreadableItem(Device device, HomeDetails home, AccessLevel access, Error? cause) => new()
    {
        Id = device.Id,
        HomeId = home.Id,
        HomeName = home.Name,
        RoomId = device.RoomReferenceId,
        Name = device.Name,
        Icon = device.Icon,
        Tile = new DisplayDeviceTileModel { Type = DeviceTileType.Invalid },
        Presence = new DisplayPresenceModel { Type = device.Presence.Type },
        CreatedAtUtc = device.CreatedAtUtc,
        UpdatedAtUtc = device.UpdatedAtUtc,
        Access = access,
        Error = DisplayDevicesV2Errors.DeviceParsingFailed(cause)
    };
}
