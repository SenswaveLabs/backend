using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.UnitTests.Devices.Types;

[Trait("Collection", "UnitTests")]
public class InterpreterTests
{
    private readonly Mock<ILogger<DeviceTileInterpreter>> _mockLogger;
    private readonly IDeviceTileInterpreter _interpreter;
    private readonly Mock<IDevicesQueryRepository> _repositoryMock;

    public InterpreterTests()
    {
        _mockLogger = new Mock<ILogger<DeviceTileInterpreter>>();
        _repositoryMock = new();
        _interpreter = new DeviceTileInterpreter(_repositoryMock.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task ShouldReturnFailureForUnsupportedTileType()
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
        Assert.False(result.IsSuccess);
    }
}
