using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Application.Devices.Features.DisplayDevices;

public sealed class DisplayDevicesHandler(
    IDevicesQueryRepository devicesQueryRepository,
    IDeviceTileInterpreter interpreter,
    IRequestClient<HomeAccessRequest> homeAccessClient,
    ILogger<DisplayDevicesHandler> logger) : IQueryHandler<DisplayDevicesQuery, List<DisplayDeviceModel>>
{
    private static string _homeAccessType = "Get";

    public async Task<Result<List<DisplayDeviceModel>>> Handle(DisplayDevicesQuery request, CancellationToken cancellationToken)
    {
        List<Device> devices = [];

        var userHasAccess = await UserHasAccess(request.UserId, request.HomeReferenceId, cancellationToken);

        if (!userHasAccess)
        {
            logger.LogWarning("[User: {userId}][HomeReferenceId: {HomeReferenceId}] User has no access to home.",
                request.UserId,
                request.HomeReferenceId);

            return Result<List<DisplayDeviceModel>>.Failure(DisplayDevicesErrors.NoAccess);
        }

        if (request.Page != int.MaxValue && request.Size != int.MaxValue && request.Page > 0 && request.Page > 0)
        {
            devices = await devicesQueryRepository
                .GetDevicesWithTiles(request.HomeReferenceId, request.Page, request.Size, cancellationToken);
        }
        else
        {
            devices = await devicesQueryRepository
                .GetDevicesWithTiles(request.HomeReferenceId, cancellationToken);
        }


        if (devices.Count == 0)
        {
            logger.LogWarning("[UserId: {UserId}][HomeReferenceId: {HomeReferenceId}] No devices found.", 
                request.UserId,
                request.HomeReferenceId);

            return Result<List<DisplayDeviceModel>>.Failure(DisplayDevicesErrors.NotFound);
        }

        var interpreted = new List<DisplayDeviceModel>();

        foreach (var device in devices)
        {
            var result = await interpreter.Interprete(device);
            interpreted.Add(result.Data);
        }

        return Result<List<DisplayDeviceModel>>.Success(interpreted);
    }

    //TODO: Common Component for Home Access
    private async Task<bool> UserHasAccess(Guid userId, Guid homeId, CancellationToken cancellationToken)
    {
        var privilegeMessage = await homeAccessClient.GetResponse<HomeAccessResponse>(
            new HomeAccessRequest
            {
                HomeId = homeId,
                UserId = userId,
                SharingType = _homeAccessType
            }, cancellationToken);

        return privilegeMessage.Message.StatusCode == InternalRequestStatus.Success;
    }
}
