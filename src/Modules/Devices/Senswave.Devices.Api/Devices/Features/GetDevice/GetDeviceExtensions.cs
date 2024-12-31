using Senswave.Abstractions.Resulting;
using Senswave.Devices.Api.Devices.Features.DisplayDevice;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Extensions;

namespace Senswave.Devices.Api.Devices.Features.GetDevice;

internal static class GetDeviceExtensions
{
    public static DeviceDto ToResponse(this Result<Device> result) => new()
    {
        Id = result.Data!.Id,
        Icon = result.Data.Icon,
        Name = result.Data.Name,
        Tile = new DeviceTileDto
        {
            Configuration = result.Data.Tile.Configuration,
            Type = result.Data.Tile.Type.FromDeviceTileType(),
            OperationId = result.Data.Tile.OperationId.ToString() ?? string.Empty,
        },
        RoomId = result.Data.RoomReferenceId
    };
}
