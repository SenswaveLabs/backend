namespace Senswave.Devices.Application.Devices.Features.TileAction;

internal class DeviceTileActionErrors
{
    public static Error DeviceNotFound => Error.NotFound("DeviceNotFound");
    public static Error NoAccess => Error.NotFound("NoAccess");
    public static Error DeviceHasNoTile => Error.NotFound("DeviceHasNoTile");
}
