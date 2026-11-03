using Senswave.Devices.Application.Devices.Features.DisplayDevices;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Integration.Homes.AccessibleHomes;

namespace Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;

public sealed class DisplayDevicesV2Handler(
    IRequestClient<AccessibleHomesRequest> accessibleHomesClient,
    IDeviceQueryRepository devicesQueryRepository,
    IDeviceService interpreter,
    ILogger<DisplayDevicesV2Handler> logger) : IQueryHandler<DisplayDevicesV2Query, DisplayDevicesV2Model>
{
    public async Task<Result<DisplayDevicesV2Model>> Handle(DisplayDevicesV2Query request, CancellationToken cancellationToken)
    {
        var accessibleHomesResponse = await accessibleHomesClient.GetResponse<AccessibleHomesResponse>(
            new AccessibleHomesRequest { UserId = request.UserId },
            cancellationToken);
        var accessibleHomes = accessibleHomesResponse.Message.Items;

        if (request.HomeReferenceId.HasValue)
        {
            accessibleHomes = accessibleHomes
                .Where(home => home.Id == request.HomeReferenceId.Value)
                .ToList();

            if (accessibleHomes.Count == 0)
            {
                logger.LogWarning("[User: {UserId}][HomeReferenceId: {HomeReferenceId}] User can not get devices for home.",
                    request.UserId,
                    request.HomeReferenceId);

                return Result<DisplayDevicesV2Model>.Failure(DisplayDevicesErrors.NoAccess);
            }
        }

        var homesById = accessibleHomes.ToDictionary(home => home.Id);
        var homeIds = homesById.Keys.ToList();
        var canCreate = accessibleHomes.Any(home => home.CanManage);

        var totalCount = homeIds.Count == 0
            ? 0
            : await devicesQueryRepository.CountDevicesForHomesV2(homeIds, request.RoomId, cancellationToken);
        var devices = homeIds.Count == 0
            ? []
            : await devicesQueryRepository.GetDevicesV2(homeIds, request.RoomId, request.Page, request.Size, cancellationToken);

        if (devices.Count == 0)
        {
            logger.LogInformation("[UserId: {UserId}][HomeReferenceId: {HomeReferenceId}] Scope has no devices (or matching filter).",
                request.UserId,
                request.HomeReferenceId);

            return Result<DisplayDevicesV2Model>.Success(new DisplayDevicesV2Model
            {
                Items = [],
                Page = request.Page,
                PageSize = request.Size,
                TotalCount = totalCount,
                CanCreate = canCreate
            });
        }

        var deviceIds = devices.Select(d => d.Id).ToList();
        var sharings = await devicesQueryRepository.GetDeviceSharingsForUser(request.UserId, deviceIds, cancellationToken);

        var items = new List<DisplayDeviceItemV2Model>();

        foreach (var device in devices)
        {
            var homeReference = device.HomeReference;
            if (homeReference is null || !homesById.TryGetValue(homeReference.HomeId, out var home))
            {
                logger.LogError("[UserId: {UserId}][DeviceId: {DeviceId}] Device has no accessible home reference.",
                    request.UserId,
                    device.Id);
                return Result<DisplayDevicesV2Model>.Failure(DisplayDevicesErrors.NoAccess);
            }

            var isOwner = homeReference.OwnerId == request.UserId;

            bool canAct;
            bool canManage;
            if (isOwner)
            {
                canAct = true;
                canManage = true;
            }
            else if (sharings.TryGetValue(device.Id, out var sharingType))
            {
                canAct = sharingType >= DeviceSharingType.Action;
                canManage = sharingType >= DeviceSharingType.Manage;
            }
            else
            {
                canAct = true;
                canManage = home.CanManage;
            }

            var result = await interpreter.Interpret(device);
            if (result.IsFailure)
            {
                logger.LogError("[UserId: {UserId}][HomeReferenceId: {HomeReferenceId}] Failed to interpret device with id {DeviceId}. Errors: {Errors}",
                    request.UserId,
                    request.HomeReferenceId,
                    device.Id,
                    result.Errors);

                return Result<DisplayDevicesV2Model>.Failure(result.Errors);
            }

            var displayModel = result.Data;
            items.Add(new DisplayDeviceItemV2Model
            {
                Id = displayModel.Id,
                HomeId = homeReference.HomeId,
                HomeName = home.Name,
                RoomId = displayModel.RoomId,
                Name = displayModel.Name,
                Icon = displayModel.Icon,
                Tile = displayModel.Tile,
                Presence = displayModel.Presence,
                CreatedAtUtc = displayModel.CreatedAtUtc,
                UpdatedAtUtc = displayModel.UpdatedAtUtc,
                CanAct = canAct,
                CanManage = canManage,
                IsOwner = isOwner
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
            CanCreate = canCreate
        });
    }
}
