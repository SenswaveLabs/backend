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
            IsOwner = model.Home.IsOwner,
            CanManage = model.Home.CanManage
        },
        CreatedAtUtc = model.CreatedAtUtc,
        UpdatedAtUtc = model.UpdatedAtUtc,
        CanAct = model.CanAct,
        CanManage = model.CanManage,
        IsOwner = model.IsOwner
    };

    internal static DeviceV2Response ToResponse(this Result<DeviceV2Model> result) => result.Data.ToResponse();
}
