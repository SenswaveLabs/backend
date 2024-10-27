using Senswave.Devices.Domain.Devices.Enums;

namespace Senswave.Devices.Domain.Devices.Extensions;

public static class DeviceTileTypeExtensions
{
    public static DeviceTileType ToDeviceTileType(this string type) => type switch
    {
        "None" => DeviceTileType.None,
        "Switch" => DeviceTileType.Switch,
        "" => DeviceTileType.Empty,
        _ => DeviceTileType.Invalid
    };

    public static string FromDeviceTileType(this DeviceTileType type) => type switch
    {
        DeviceTileType.None => "None",
        DeviceTileType.Switch => "Switch",
        _ => "",
    };
}
