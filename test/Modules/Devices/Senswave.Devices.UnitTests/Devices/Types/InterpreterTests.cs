using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.UnitTests.Devices.Types;

[Trait("Collection", "UnitTests")]
public class InterpreterTests
{
    private readonly Mock<ILogger<DeviceService>> _mockLogger;
    private readonly DeviceService _interpreter;
    private readonly Mock<IDeviceQueryRepository> _repositoryMock;
    private readonly Mock<IPublishMessageBus> _publishMessageBus = new();

    public InterpreterTests()
    {
        _mockLogger = new Mock<ILogger<DeviceService>>();
        _repositoryMock = new();
        _interpreter = new DeviceService(_publishMessageBus.Object, _repositoryMock.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task InterpretationFailReturnsInvalidWidget()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var device = new Device
        {
            Id = deviceId,
            RoomReferenceId = roomId,
            Name = "UnsupportedDevice",
            Icon = "unsupported-icon.png",
            Tile = new DeviceTile
            {
                Type = (DeviceTileType)999
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await _interpreter.Interpret(device);

        // Assert
        Assert.Equal(DeviceTileType.Invalid, result.Tile.Type);
    }
}
