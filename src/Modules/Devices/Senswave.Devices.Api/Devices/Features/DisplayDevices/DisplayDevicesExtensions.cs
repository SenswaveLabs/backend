using Senswave.Abstractions.Resulting;
using Senswave.Devices.Api.Devices.Features.DisplayDevice;
using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Api.Devices.Features.DisplayDevices;

internal static class DisplayDevicesExtensions
{
    internal static DisplayDevicesResponse ToResponse(this Result<List<DisplayDeviceModel>> result) => new()
    {
        Items = result.Data.Select(x => x.ToDto()).ToList()
    };
}
