using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.UnitTests.Devices.Types.Switch;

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
    public async Task ShouldHandleSwitchTileWithTrueValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var operationValues = new List<OperationValue>
        {
            new OperationValue { Value = "true", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1) },
            new OperationValue { Value = "false", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) }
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
                    OperationValues = operationValues
                }
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await _interpreter.Interpret(device);

        // Assert
        Assert.True(result.IsSuccess);
        var model = result.Data;
        Assert.Equal(deviceId, model.Id);
        Assert.Equal(roomId, model.RoomId);
        Assert.Equal("SwitchDevice", model.Name);
        Assert.Equal("switch-icon.png", model.Icon);
        Assert.NotNull(model.Display);
        Assert.Equal("true", model.Display["current"]!.ToString());
    }

    [Fact]
    public async Task Interprete_ShouldHandleSwitchTileWithFalseValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var operationValues = new List<OperationValue>
        {
            new OperationValue { Value = "false", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1) },
            new OperationValue { Value = "true", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) }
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
                    OperationValues = operationValues
                }
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await _interpreter.Interpret(device);

        // Assert
        Assert.True(result.IsSuccess);
        var model = result.Data;
        Assert.Equal(deviceId, model.Id);
        Assert.Equal(roomId, model.RoomId);
        Assert.Equal("SwitchDevice", model.Name);
        Assert.Equal("switch-icon.png", model.Icon);
        Assert.NotNull(model.Display);
        Assert.Equal("false", model.Display["current"]!.ToString());
    }
}
