using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Application.Devices.Features.DisplayDevice;

internal sealed class DisplayDeviceHandler(
    IDevicesQueryRepository queryRepository,
    IDeviceTileInterpreter interpreter,
    IRequestClient<HomeAccessRequest> homeAccessClient,
    ILogger<DisplayDeviceHandler> logger) : IQueryHandler<DisplayDeviceQuery, DisplayDeviceModel>
{
    private static string _homeAccessType = "Get";

    public async Task<Result<DisplayDeviceModel>> Handle(DisplayDeviceQuery request, CancellationToken cancellationToken)
    {
        var device = await queryRepository.GetDeviceWithTile(request.DeviceId, cancellationToken);

        if (device == null)
        {
            logger.LogWarning("[UserId: {UserId}][DeviceId: {DeviceId}] Device not found.", request.UserId, request.DeviceId);
            return Result<DisplayDeviceModel>.Failure(DisplayDeviceErrors.NotFound);
        }

        var userHasAccess = await UserHasAccess(request.UserId, device.HomeReferenceId, cancellationToken);

        if (!userHasAccess)
        {
            logger.LogWarning("[UserId: {UserId}][DeviceId: {DeviceId}] User has no access to device.", request.UserId, request.DeviceId);
            return Result<DisplayDeviceModel>.Failure(DisplayDeviceErrors.NoAccess);
        }

        var data = await interpreter.Interprete(device);

        return Result<DisplayDeviceModel>.Success(data.Data);
    }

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
