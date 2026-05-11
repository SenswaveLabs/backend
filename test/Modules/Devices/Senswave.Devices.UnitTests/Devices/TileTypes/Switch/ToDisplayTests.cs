using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.TileTypes;
using Senswave.Devices.Domain.Devices.Types;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.UnitTests.Devices.TileTypes.Switch;

[Trait("Collection", "UnitTests")]
public class ToDisplayTests
{
    private readonly DeviceService _interpreter;

    public ToDisplayTests()
    {
        var operationFactory = new OperationFactory(
            new Mock<ILogger<IOperation>>().Object,
            new Mock<ILogger<OperationFactory>>().Object);

        var deviceTileFactory = new DeviceTileFactory(
            operationFactory,
            new Mock<ILogger<DeviceTileFactory>>().Object,
            new Mock<ILogger<IDeviceTile>>().Object);
        var deviceFactory = new DeviceFactory(
            deviceTileFactory,
            operationFactory,
            new Mock<IDeviceQueryRepository>().Object,
            new Mock<ILogger<DeviceFactory>>().Object,
            new Mock<ILogger<IDevice>>().Object);
        _interpreter = new DeviceService(
            operationFactory,
            deviceFactory,
            new Mock<IPublishMessageBus>().Object,
            new Mock<IDeviceQueryRepository>().Object,
            new Mock<ILogger<DeviceService>>().Object);
    }

    [Fact]
    public async Task InterpretedWithTrueValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var device = new Device
        {
            Id = deviceId,
            RoomReferenceId = roomId,
            Name = "SwitchDevice",
            Icon = "switch-icon.png",
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                SwitchOperation = new Operation
                {
                    Type = OperationType.Boolean,
                    Values =
                    [
                        new() { Value = true, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1) },
                        new() { Value = false, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) }
                    ]
                }
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await _interpreter.Interpret(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(deviceId, result.Data.Id);
        Assert.Equal(roomId, result.Data.RoomId);
        Assert.Equal("SwitchDevice", result.Data.Name);
        Assert.Equal("switch-icon.png", result.Data.Icon);
        Assert.NotNull(result.Data.Tile);
        Assert.True(result.Data.Tile.Value!.GetValue<bool>());
    }

    [Fact]
    public async Task InterpretedWithFalseValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var device = new Device
        {
            Id = deviceId,
            RoomReferenceId = roomId,
            Name = "SwitchDevice",
            Icon = "switch-icon.png",
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                SwitchOperation = new Operation
                {
                    Type = OperationType.Boolean,
                    Values =
                    [
                        new() { Value = false, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1) },
                        new() { Value = true, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) }
                    ]
                }
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await _interpreter.Interpret(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(deviceId, result.Data.Id);
        Assert.Equal(roomId, result.Data.RoomId);
        Assert.Equal("SwitchDevice", result.Data.Name);
        Assert.Equal("switch-icon.png", result.Data.Icon);
        Assert.NotNull(result.Data.Tile);
        Assert.False(result.Data.Tile.Value!.GetValue<bool>());
    }

    [Fact]
    public async Task InterpretedWithNullValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var device = new Device
        {
            Id = deviceId,
            RoomReferenceId = roomId,
            Name = "SwitchDevice",
            Icon = "switch-icon.png",
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                SwitchOperation = new Operation { Type = OperationType.Boolean }
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await _interpreter.Interpret(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(deviceId, result.Data.Id);
        Assert.Equal(roomId, result.Data.RoomId);
        Assert.Equal("SwitchDevice", result.Data.Name);
        Assert.Equal("switch-icon.png", result.Data.Icon);
        Assert.NotNull(result.Data.Tile);
        Assert.Null(result.Data.Tile.Value);
    }
}
