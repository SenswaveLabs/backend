using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;

namespace Senswave.Devices.Api.Devices.GetDevice;

internal static class GetDeviceExtensions
{
    public static DeviceDto ToResponse(this Result<Device> result) => new()
    {
        Id = result.Data.Id,
        Icon = result.Data.Icon,
        Name = result.Data.Name,
        Tile = result.Data.Tile.ToDto(),
        Presence = result.Data.Presence.ToDto(),
        RoomId = result.Data.RoomReferenceId
    };

    public static DeviceTileDto ToDto(this DeviceTile tile) => new()
    {
        Type = tile.Type.FromDeviceTileType(),
        OperationId = tile.SwitchOperationId?.ToString(),
        DisplayableOperationId = tile.DisplayableOperationId?.ToString(),
        Configuration = tile.Configuration,
    };

    public static DevicePresenceDto ToDto(this DevicePresence? presence) => new()
    {
        Type = (presence?.Type ?? DevicePresenceType.Default).FromDevicePresenceType(),
        OperationId = presence?.OperationId?.ToString(),
    };
}
