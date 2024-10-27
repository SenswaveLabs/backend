using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Application.Devices.Services;

namespace Senswave.Devices.UnitTests.Devices.Types.Switch;

[Trait("Collection", "UnitTests")]
public class ProcessingTests
{
    private static Device CreateDevice(DeviceTileType type, List<OperationValue> values) => new()
    {
        Tile = new()
        {
            Type = type,
            Operation = new()
            {
                OperationValues = values
            }
        }
    };

    [Fact]
    public void TrueSwitchTileDataProcessed()
    {
        // Arrange
        var data = new List<OperationValue>()
        {
            new()
            {
                Value = "true",
                ProcessedAtUtc = DateTime.UtcNow
            }
        };
        var device = CreateDevice(DeviceTileType.Switch, data);

        var logger = Mock.Of<ILogger<DeviceTileDataAssembler>>()!;
        var assembler = new DeviceTileDataAssembler(logger);

        // Act
        var result = assembler.Assemble(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("{\"State\":\"On\"}", result.Data);
    }

    [Fact]
    public void FalseSwitchTileDataProcessed()
    {
        // Arrange
        var data = new List<OperationValue>()
        {
            new()
            {
                Value = "false",
                ProcessedAtUtc = DateTime.UtcNow
            }
        };
        var device = CreateDevice(DeviceTileType.Switch, data);

        var logger = Mock.Of<ILogger<DeviceTileDataAssembler>>()!;
        var assembler = new DeviceTileDataAssembler(logger);

        // Act
        var result = assembler.Assemble(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("{\"State\":\"Off\"}", result.Data);
    }

    [Fact]
    public void SwitchTileDataProcessedWithEmptyOperationValuesList()
    {
        // Arrange
        var device = CreateDevice(DeviceTileType.Switch, []);

        var logger = Mock.Of<ILogger<DeviceTileDataAssembler>>()!;
        var assembler = new DeviceTileDataAssembler(logger);

        // Act
        var result = assembler.Assemble(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("{\"State\":\"Unknown\"}", result.Data);
    }

    [Fact]
    public void SwitchTileDataProcessedWithMultipleOperationValues()
    {
        // Arrange
        var data = new List<OperationValue>()
        {
            new()
            {
                Value = "false",
                ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-2)
            },
            new()
            {
                Value = "false",
                ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1)
            },
            new()
            {
                Value = "true",
                ProcessedAtUtc = DateTime.UtcNow
            }
        };
        var device = CreateDevice(DeviceTileType.Switch, data);

        var logger = Mock.Of<ILogger<DeviceTileDataAssembler>>()!;
        var assembler = new DeviceTileDataAssembler(logger);

        // Act
        var result = assembler.Assemble(device);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("{\"State\":\"On\"}", result.Data);
    }
}
