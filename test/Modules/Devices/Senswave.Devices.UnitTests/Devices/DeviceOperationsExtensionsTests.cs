using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Devices;

[Trait("Collection", "UnitTests")]
public class DeviceOperationsExtensionsTests
{
    private static readonly Guid Primary = Guid.NewGuid();
    private static readonly Guid Reading = Guid.NewGuid();
    private static readonly Guid OtherReading = Guid.NewGuid();

    private static Device DisplayDevice() => new()
    {
        Tile = new DeviceTile
        {
            Type = DeviceTileType.Display,
            DisplayableOperationId = Primary,
            Configuration = new JsonObject
            {
                ["unit"] = "°C",
                ["readings"] = new JsonArray(
                    new JsonObject { ["operationId"] = Reading.ToString(), ["unit"] = "%" },
                    new JsonObject { ["operationId"] = OtherReading.ToString(), ["unit"] = "" })
            }
        },
        Presence = new DevicePresence { Type = DevicePresenceType.BooleanOperation, OperationId = Reading }
    };

    [Fact]
    public void RemovingMainOperationResetsTileToDefault()
    {
        // Arrange
        var device = DisplayDevice();

        // Act
        var changed = device.RemoveOperations([Primary]);

        // Assert
        Assert.True(changed);
        Assert.Equal(DeviceTileType.Default, device.Tile.Type);
        Assert.Null(device.Tile.DisplayableOperationId);
        Assert.Empty(device.Tile.Configuration);
        Assert.Equal(DevicePresenceType.BooleanOperation, device.Presence!.Type);
    }

    [Fact]
    public void RemovingReadingKeepsTileAndOtherReadings()
    {
        // Arrange
        var device = DisplayDevice();
        var originalConfiguration = device.Tile.Configuration;

        // Act
        var changed = device.Tile.RemoveOperations([Reading]);

        // Assert
        Assert.True(changed);
        Assert.Equal(DeviceTileType.Display, device.Tile.Type);
        Assert.Equal(Primary, device.Tile.DisplayableOperationId);
        Assert.NotSame(originalConfiguration, device.Tile.Configuration);
        var readings = device.Tile.Configuration["readings"]!.AsArray();
        Assert.Single(readings);
        Assert.Equal(OtherReading.ToString(), readings[0]!["operationId"]!.GetValue<string>());
        Assert.Equal("°C", device.Tile.Configuration["unit"]!.GetValue<string>());
    }

    [Fact]
    public void RemovingPresenceOperationResetsPresenceToDefault()
    {
        // Arrange
        var device = DisplayDevice();

        // Act
        var changed = device.Presence!.RemoveOperations([Reading]);

        // Assert
        Assert.True(changed);
        Assert.Equal(DevicePresenceType.Default, device.Presence!.Type);
        Assert.Null(device.Presence!.OperationId);
    }

    [Fact]
    public void RemovingUnusedOperationChangesNothing()
    {
        // Arrange
        var device = DisplayDevice();

        // Act
        var changed = device.RemoveOperations([Guid.NewGuid()]);

        // Assert
        Assert.False(changed);
        Assert.Equal(2, device.Tile.Configuration["readings"]!.AsArray().Count);
        Assert.Equal(Reading, device.Presence!.OperationId);
    }

    [Fact]
    public void RemovingSwitchOperationResetsSwitchTile()
    {
        // Arrange
        var operation = Guid.NewGuid();
        var tile = new DeviceTile { Type = DeviceTileType.Switch, SwitchOperationId = operation };

        // Act
        var changed = tile.RemoveOperations([operation]);

        // Assert
        Assert.True(changed);
        Assert.Equal(DeviceTileType.Default, tile.Type);
        Assert.Null(tile.SwitchOperationId);
    }
}
