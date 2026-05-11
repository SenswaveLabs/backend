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

namespace Senswave.Devices.UnitTests.Devices.TileTypes.Display;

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
    public async Task InterpretedWithNumericValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var device = new Device
        {
            Id = deviceId,
            RoomReferenceId = roomId,
            Name = "DisplayDevice",
            Icon = "display-icon.png",
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Display,
                Configuration = new() { ["unit"] = "°C" },
                DisplayableOperation = new Operation
                {
                    Type = OperationType.Number,
                    Values =
                    [
                        new() { Value = 21.5, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1) },
                        new() { Value = 20.0, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) }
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
        Assert.Equal(DeviceTileType.Display, result.Data.Tile.Type);
        Assert.Equal("°C", result.Data.Tile.Configuration!["unit"]!.GetValue<string>());
        Assert.NotNull(result.Data.Tile.Value);
        Assert.Equal(21.5, result.Data.Tile.Value.GetValue<double>());
    }

    [Fact]
    public async Task InterpretedWithNullValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var device = new Device
        {
            Id = deviceId,
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Display,
                Configuration = new() { ["unit"] = "km/h" },
                DisplayableOperation = new Operation { Type = OperationType.Number }
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await _interpreter.Interpret(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(DeviceTileType.Display, result.Data.Tile.Type);
        Assert.Equal("km/h", result.Data.Tile.Configuration!["unit"]!.GetValue<string>());
        Assert.Null(result.Data.Tile.Value);
    }
}
