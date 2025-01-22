using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;

namespace Senswave.Devices.IntegrationTests.Utils;

public static class DevicesUtils
{
    public static Device SwitchDevice => new()
    {
        Id = Guid.NewGuid(),
        Tile = new DeviceTile
        {
            Type = DeviceTileType.Switch,
            Operation = new()
            {
                Values =
                [
                    new()
                    {
                        InternalValue = new() {["value"]="true"},
                        ProcessedAtUtc = DateTime.UtcNow
                    }
                ]
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        }
    };

    public static Device Device => new()
    {
        Id = Guid.NewGuid(),
        Tile = new DeviceTile
        {
            Type = DeviceTileType.Default,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        }
    };
}
