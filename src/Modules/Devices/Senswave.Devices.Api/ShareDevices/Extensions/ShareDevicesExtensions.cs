using Senswave.Devices.Api.ShareDevices.Features.PostDeviceSharings;
using Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;
using Senswave.Devices.Domain.ShareDevices.Entites;

namespace Senswave.Devices.Api.ShareDevices.Extensions;

internal static class ShareDevicesExtensions
{

    public static PostDeviceSharingsCommand ToCommand(this PostDeviceSharingsDto dto, Guid userId) => new()
    {
        UserId = userId,
        FriendEmail = dto.FriendEmail,
        DeviceSharings = dto.DeviceSharings
                .Select(x => x.ToCommandItem())
                .ToList()
    };

    public static DeviceSharingItemCommand ToCommandItem(this PostDeviceSharingsItemDto dto) => new()
    {
        DeviceId = dto.DeviceId,
        SharingType = dto.SharingType.ToSharingType()
    };

    public static DeviceSharingType? ToSharingType(this string type) => type switch
    {
        "Invoke" => DeviceSharingType.Invoke,
        "Manage" => DeviceSharingType.Manage,
        "Get" => DeviceSharingType.Get,
        _ => null
    };
}
