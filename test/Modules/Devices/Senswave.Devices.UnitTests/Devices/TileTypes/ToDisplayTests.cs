using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.TileTypes;
using Senswave.Devices.Domain.Devices.Types;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;

namespace Senswave.Devices.UnitTests.Devices.TileTypes;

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
    public async Task InterpretationFailReturnsInvalidWidget()
    {
        // Arrange
        var device = new Device
        {
            Id = Guid.NewGuid(),
            RoomReferenceId = Guid.NewGuid(),
            Name = "UnsupportedDevice",
            Icon = "unsupported-icon.png",
            Tile = new DeviceTile { Type = (DeviceTileType)999 },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await _interpreter.Interpret(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(DeviceTileType.Invalid, result.Data.Tile.Type);
    }
}
