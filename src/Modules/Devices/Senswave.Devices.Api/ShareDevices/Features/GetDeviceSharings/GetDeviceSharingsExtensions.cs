using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.ShareDevices.Features.GetDeviceSharings;
using Senswave.Devices.Domain.ShareDevices.Extensions;

namespace Senswave.Devices.Api.ShareDevices.Features.GetDeviceSharings;

internal static class GetDeviceSharingsExtensions
{
    public static GetDeviceSharingsResponse ToResponse(this Result<List<DeviceSharingModel>> result) => new()
    {
        Items = result.Data.Select(x => x.ToDto()).ToList()
    };

    public static DeviceSharingDto ToDto(this DeviceSharingModel model) => new()
    {
        SharingId = model.SharingId,
        FriendEmail = model.FriendEmail,
        SharingType = model.SharingType.FromDeviceSharingType()
    };
}
