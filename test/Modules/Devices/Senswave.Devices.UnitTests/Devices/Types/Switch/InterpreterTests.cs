using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.UnitTests.Devices.Types.Switch;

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
    public async Task InterpretedWithTrueValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var operationValues = new List<OperationValue>
        {
            new() { Value = true, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1) },
            new() { Value = false, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) }
        };
        var device = new Device
        {
            Id = deviceId,
            RoomReferenceId = roomId,
            Name = "SwitchDevice",
            Icon = "switch-icon.png",
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                Operation = new Operation
                {
                    Values = operationValues
                }
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var model = await _interpreter.Interpret(device);

        // Assert
        Assert.Equal(deviceId, model.Id);
        Assert.Equal(roomId, model.RoomId);
        Assert.Equal("SwitchDevice", model.Name);
        Assert.Equal("switch-icon.png", model.Icon);
        Assert.NotNull(model.Tile);
        Assert.True(model.Tile.Value!.GetValue<bool>());
    }

    [Fact]
    public async Task InterpretedWithFalseValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var operationValues = new List<OperationValue>
        {
            new() { Value = false, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1) },
            new() { Value = true, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) }
        };
        var device = new Device
        {
            Id = deviceId,
            RoomReferenceId = roomId,
            Name = "SwitchDevice",
            Icon = "switch-icon.png",
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                Operation = new Operation
                {
                    Values = operationValues
                }
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var model = await _interpreter.Interpret(device);

        // Assert
        Assert.Equal(deviceId, model.Id);
        Assert.Equal(roomId, model.RoomId);
        Assert.Equal("SwitchDevice", model.Name);
        Assert.Equal("switch-icon.png", model.Icon);
        Assert.NotNull(model.Tile);
        Assert.False(model.Tile.Value!.GetValue<bool>());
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
                Operation = new Operation()
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var model = await _interpreter.Interpret(device);

        // Assert
        Assert.Equal(deviceId, model.Id);
        Assert.Equal(roomId, model.RoomId);
        Assert.Equal("SwitchDevice", model.Name);
        Assert.Equal("switch-icon.png", model.Icon);
        Assert.NotNull(model.Tile);
        Assert.Null(model.Tile.Value);
    }
}
