using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.TileTypes;
using Senswave.Devices.Domain.Devices.Types;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Devices.TileTypes.Switch;

[Trait("Collection", "UnitTests")]
public class PreprocessValueTests
{
    private readonly Mock<IDeviceQueryRepository> _devicesQueryRepositoryMock;
    private readonly Mock<ILogger<DeviceService>> _loggerMock;
    private readonly Mock<IPublishMessageBus> _publishMessageBus = new();
    private readonly DeviceService assembler;

    public PreprocessValueTests()
    {
        _devicesQueryRepositoryMock = new Mock<IDeviceQueryRepository>();
        _loggerMock = new Mock<ILogger<DeviceService>>();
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
            _devicesQueryRepositoryMock.Object,
            new Mock<ILogger<DeviceFactory>>().Object,
            new Mock<ILogger<IDevice>>().Object);
        assembler = new DeviceService(operationFactory, deviceFactory, _publishMessageBus.Object, _devicesQueryRepositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ReturnsTrueWhenHasNoOperationValue()
    {
        // Arrange
        var tileAction = JsonValue.Create("");

        var deviceId = Guid.NewGuid();
        var operationId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                SwitchOperationId = operationId,
                SwitchOperation = new()
                {
                    Id = operationId,
                    Type = OperationType.Boolean,
                    Values = []
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevice(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.PreprocessValueForTileMessage(deviceId, tileAction!, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data.Value.GetValue<bool>());
    }

    [Fact]
    public async Task ReturnsFalseWhenLastValueTrue()
    {
        // Arrange
        var tileAction = JsonValue.Create("");
        var deviceId = Guid.NewGuid();
        var operationId = Guid.NewGuid();

        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                SwitchOperationId = operationId,
                SwitchOperation = new()
                {
                    Id = operationId,
                    Type = OperationType.Boolean,
                    Values = [
                        new(){ ProcessedAtUtc = DateTime.UtcNow, Value = true },
                        new(){ ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1), Value = false }
                    ]
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevice(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.PreprocessValueForTileMessage(deviceId, tileAction!, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Data.Value.GetValue<bool>());
    }

    [Fact]
    public async Task ReturnsTrueWhenLastValueFalse()
    {
        // Arrange
        var tileAction = JsonValue.Create("");
        var deviceId = Guid.NewGuid();
        var operationId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                SwitchOperationId = operationId,
                SwitchOperation = new()
                {
                    Id = operationId,
                    Type = OperationType.Boolean,
                    Values = [
                        new(){ ProcessedAtUtc = DateTime.UtcNow, Value = false },
                        new(){ ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1), Value = true }
                    ]
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevice(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.PreprocessValueForTileMessage(deviceId, tileAction!, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data.Value.GetValue<bool>());
    }

    [Fact]
    public async Task UsesProvidedTrueValue()
    {
        // Arrange
        var tileAction = JsonValue.Create(true);
        var deviceId = Guid.NewGuid();
        var operationId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                SwitchOperationId = operationId,
                SwitchOperation = new()
                {
                    Id = operationId,
                    Type = OperationType.Boolean,
                    Values = [
                        new(){ ProcessedAtUtc = DateTime.UtcNow, Value = false},
                        new(){ ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1), Value = true}
                    ]
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevice(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.PreprocessValueForTileMessage(deviceId, tileAction!, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data.Value.GetValue<bool>());
    }

    [Fact]
    public async Task UsesProvidedFalseValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var tileAction = JsonValue.Create(false);
        var operationId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                SwitchOperationId = operationId,
                SwitchOperation = new()
                {
                    Id = operationId,
                    Type = OperationType.Boolean,
                    Values = [
                        new(){ ProcessedAtUtc = DateTime.UtcNow, Value = false},
                        new(){ ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1), Value = true}
                    ]
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevice(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.PreprocessValueForTileMessage(deviceId, tileAction!, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Data.Value.GetValue<bool>());
    }

    [Fact]
    public async Task FailsWhenInvalidValueType()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var tileAction = JsonValue.Create(1);
        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevice(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Device?)null);
        // Act
        var result = await assembler.PreprocessValueForTileMessage(deviceId, tileAction!, CancellationToken.None);
        // Assert
        Assert.True(result.IsFailure);
    }
}
