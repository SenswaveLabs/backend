
namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public class GetDevicesErrors
{
    public static Error DevicesNotFound => Error.NotFound("DevicesNotFound", "Devices not found.");
}
