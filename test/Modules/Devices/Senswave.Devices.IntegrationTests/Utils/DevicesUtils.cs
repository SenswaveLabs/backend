using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;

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
                OperationValues = new List<OperationValue>
                {
                    new()
                    {
                        Value = "true",
                        ProcessedAtUtc = DateTime.UtcNow
                    }
                }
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
            Type = DeviceTileType.None,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        }
    };
}
