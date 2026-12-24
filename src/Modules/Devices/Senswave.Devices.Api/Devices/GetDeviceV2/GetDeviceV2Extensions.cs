using Senswave.Abstractions.Resulting;
using Senswave.Devices.Api.Devices.GetDevice;
using Senswave.Devices.Application.Devices.Features.GetDeviceV2;

namespace Senswave.Devices.Api.Devices.GetDeviceV2;

internal static class GetDeviceV2Extensions
{
    internal static DeviceV2Response ToResponse(this DeviceV2Model model) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Icon = model.Icon,
        Room = model.Room is null
            ? null
            : new DeviceRoomV2Dto { Id = model.Room.Id, Name = model.Room.Name },
        Home = new DeviceHomeV2Dto
        {
            Id = model.Home.Id,
            Name = model.Home.Name,
            Icon = model.Home.Icon,
            Permissions = model.Home.Access.ToManagementPermissionsDto()
        },
        Tile = model.Tile.ToDto(),
        Presence = model.Presence.ToDto(),
        CreatedAtUtc = model.CreatedAtUtc,
        UpdatedAtUtc = model.UpdatedAtUtc,
        Permissions = model.Access.ToPermissionsDto()
    };

    internal static DeviceV2Response ToResponse(this Result<DeviceV2Model> result) => result.Data.ToResponse();
}
