using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Devices.Features.GetDevices;

namespace Senswave.Devices.Api.Devices.GetDevices;

internal static class GetDevicesExtensions
{
    internal static GetDevicesResponse ToResponse(this GetDevicesModel model) => new()
    {
        Items = model.Items.Select(item => new DeviceListItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Icon = item.Icon,
            CreatedAtUtc = item.CreatedAtUtc,
            UpdatedAtUtc = item.UpdatedAtUtc,
            Permissions = new ManagementPermissionsDto { Manages = item.CanManage, Owns = item.IsOwner },
            Room = item.Room is null
                ? null
                : new DeviceListRoomDto { Id = item.Room.Id, Name = item.Room.Name },
            Home = new DeviceListHomeDto { Id = item.Home.Id, Name = item.Home.Name, Icon = item.Home.Icon }
        }).ToList(),
        Page = model.Page,
        PageSize = model.PageSize,
        TotalCount = model.TotalCount,
        Permissions = new ListPermissionsDto { Creates = model.CanCreate }
    };

    internal static GetDevicesResponse ToResponse(this Result<GetDevicesModel> result) => result.Data.ToResponse();
}
