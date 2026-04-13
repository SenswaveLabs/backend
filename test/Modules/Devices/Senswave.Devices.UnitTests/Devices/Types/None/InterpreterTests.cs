using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.UnitTests.Devices.Types.None;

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
    public async Task InterpretecCorrectly()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var device = new Device
        {
            Id = deviceId,
            RoomReferenceId = roomId,
            Name = "Device1",
            Icon = "icon.png",
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Default
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var model = await _interpreter.Interpret(device);

        // Assert
        Assert.Equal(deviceId, model.Id);
        Assert.Equal(roomId, model.RoomId);
        Assert.Equal("Device1", model.Name);
        Assert.Equal("icon.png", model.Icon);
        Assert.Null(model.Tile.Value);
    }
}
