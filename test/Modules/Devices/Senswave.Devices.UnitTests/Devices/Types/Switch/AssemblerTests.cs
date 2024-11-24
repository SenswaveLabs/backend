using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types.Boolean;

namespace Senswave.Devices.UnitTests.Devices.Types.Switch;

[Trait("Collection", "UnitTests")]
public class AssemblerTests
{
    private readonly Mock<IDevicesQueryRepository> _devicesQueryRepositoryMock;
    private readonly Mock<ILogger<DeviceTileValueAssembler>> _loggerMock;
    private readonly DeviceTileValueAssembler assembler;

    public AssemblerTests()
    {
        _devicesQueryRepositoryMock = new Mock<IDevicesQueryRepository>();
        _loggerMock = new Mock<ILogger<DeviceTileValueAssembler>>();
        assembler = new DeviceTileValueAssembler(_devicesQueryRepositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ReturnsOnWhenHasNoOperationValue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile 
            {
                Type = DeviceTileType.Switch,
                Operation = new()
                {
                    OperationType = OperationType.BooleanValue,
                    OperationValues = []
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDeviceWithTile(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.Assemble(deviceId, "", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(BooleanOperation.On, result.Data);
    }

    [Fact]
    public async Task ReturnsFalseWhenLastValueTrue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                Operation = new()
                {
                    OperationType = OperationType.BooleanValue,
                    OperationValues = [
                        new(){ ProcessedAtUtc = DateTime.UtcNow, Value = "true"},
                        new(){ ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1), Value = "false"}
                    ]
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDeviceWithTile(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.Assemble(deviceId, "", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(BooleanOperation.Off, result.Data);
    }

    [Fact]
    public async Task ReturnsTrueWhenLastValueFalse()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                Operation = new()
                {
                    OperationType = OperationType.BooleanValue,
                    OperationValues = [
                        new(){ ProcessedAtUtc = DateTime.UtcNow, Value = "false"},
                        new(){ ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1), Value = "true"}
                    ]
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDeviceWithTile(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.Assemble(deviceId, "", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(BooleanOperation.On, result.Data);
    }

    [Fact]
    public async Task UsesIncomingValueIfTrue()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                Operation = new()
                {
                    OperationType = OperationType.BooleanValue,
                    OperationValues = [
                        new(){ ProcessedAtUtc = DateTime.UtcNow, Value = "false"},
                        new(){ ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1), Value = "true"}
                    ]
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDeviceWithTile(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.Assemble(deviceId, BooleanOperation.On, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(BooleanOperation.On, result.Data);
    }

    [Fact]
    public async Task UsesIncomingValueIfFalse()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Switch,
                Operation = new()
                {
                    OperationType = OperationType.BooleanValue,
                    OperationValues = [
                        new(){ ProcessedAtUtc = DateTime.UtcNow, Value = "false"},
                        new(){ ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1), Value = "true"}
                    ]
                }
            }
        };

        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDeviceWithTile(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        // Act
        var result = await assembler.Assemble(deviceId, BooleanOperation.Off, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(BooleanOperation.Off, result.Data);
    }
}
