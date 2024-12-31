using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Api.Devices.Features.DisplayDevice;

internal static class DsiplayDeviceExtensions
{
    internal static DisplayDeviceDto ToDto(this DisplayDeviceModel model) => new()
    {
        Id = model.Id,
        RoomId = model.RoomId,
        Icon = model.Icon,
        Name = model.Name,
        Display = model.Display,
        Type = model.Type.FromDeviceTileType(),
        CreatedAtUtc = model.CreatedAtUtc,
        UpdatedAtUtc = model.UpdatedAtUtc,
    };

    internal static DisplayDeviceDto ToDto(this Result<DisplayDeviceModel> result) => result.Data.ToDto();
}
