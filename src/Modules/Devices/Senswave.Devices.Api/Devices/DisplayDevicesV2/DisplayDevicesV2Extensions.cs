using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;

namespace Senswave.Devices.Api.Devices.DisplayDevicesV2;

internal static class DisplayDevicesV2Extensions
{
    internal static DisplayDevicesV2Response ToResponse(this DisplayDevicesV2Model model) => new()
    {
        Items = [.. model.Items.Select(x => new DisplayDeviceV2Dto
        {
            Id = x.Id,
            Home = new DisplayDeviceHomeV2Dto { Id = x.HomeId, Name = x.HomeName },
            RoomId = x.RoomId,
            Name = x.Name,
            Icon = x.Icon,
            Tile = new DisplayDeviceTileV2Dto
            {
                Type = x.Tile.Type.FromDeviceTileType(),
                Value = x.Tile.Value,
                Configuration = x.Tile.Configuration
            },
            Presence = new DisplayDevicePresenceV2Dto
            {
                Type = x.Presence.Type.FromDevicePresenceType(),
                Value = x.Presence.Type == DevicePresenceType.BooleanOperation ? x.Presence.Value : null,
                LastSeenAtUtc = x.Presence.Type == DevicePresenceType.BooleanOperation ? x.Presence.LastSeenAtUtc : null
            },
            CreatedAtUtc = x.CreatedAtUtc,
            UpdatedAtUtc = x.UpdatedAtUtc,
            Permissions = x.Access.ToPermissionsDto(),
            Error = x.Error is null
                ? null
                : new DisplayDeviceErrorV2Dto { Code = x.Error.Code, Description = x.Error.Description }
        })],
        Page = model.Page,
        PageSize = model.PageSize,
        TotalCount = model.TotalCount,
        Permissions = new ListPermissionsDto { Creates = model.CanCreate }
    };

    internal static DisplayDevicesV2Response ToResponse(this Result<DisplayDevicesV2Model> result) => result.Data.ToResponse();
}
