using Senswave.Devices.Application.Devices.Features.UpdateDevice;
using Senswave.Devices.Domain.Devices.Extensions;

namespace Senswave.Devices.Api.Devices.Features.UpdateDevice;


internal static class UpdateDeviceExtensions
{
    public static UpdateDeviceCommand ToCommand(this UpdateDeviceRequest dto, Guid userId, Guid deviceID) => new()
    {
        DeviceId = deviceID,
        OwnerId = userId,
        RoomId = dto.RoomId,

        Icon = dto.Icon,
        Name = dto.Name,

        OperationId = dto.OperationId,
        Type = dto.Type.ToDeviceTileType(),
        Configuration = dto.Configuration,
    };
}
