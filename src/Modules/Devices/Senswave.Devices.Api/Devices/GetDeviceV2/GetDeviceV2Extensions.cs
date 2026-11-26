using Senswave.Abstractions.Resulting;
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
            Permissions = new ManagementPermissionsDto { Manages = model.Home.CanManage, Owns = model.Home.IsOwner }
        },
        CreatedAtUtc = model.CreatedAtUtc,
        UpdatedAtUtc = model.UpdatedAtUtc,
        Permissions = new PermissionsDto { Acts = model.CanAct, Manages = model.CanManage, Owns = model.IsOwner }
    };

    internal static DeviceV2Response ToResponse(this Result<DeviceV2Model> result) => result.Data.ToResponse();
}
