using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.TileTypes;
using Senswave.Devices.Domain.Devices.Types;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;

namespace Senswave.Devices.UnitTests.Devices.Types;

[Trait("Collection", "UnitTests")]
public class CustomizableDeviceDisplayTests
{
    private readonly Mock<IDeviceTile> _tile = new();
    private readonly CustomizableDevice _device;

    public CustomizableDeviceDisplayTests()
    {
        var operationFactory = new OperationFactory(
            TimeProvider.System,
            new Mock<ILogger<IOperation>>().Object,
            new Mock<ILogger<OperationFactory>>().Object);
        _device = new CustomizableDevice(
            new Device { Name = "Lamp", Tile = new DeviceTile { Type = DeviceTileType.Switch } },
            _tile.Object,
            operationFactory,
            new Mock<ILogger<IDevice>>().Object);
    }

    [Fact]
    public async Task TileFailureIsKeptAsDeviceError()
    {
        // Arrange
        var error = Error.Failure("BrokenTile", "The tile is broken.");
        _tile.Setup(x => x.ToDisplay()).Returns(Result<DisplayDeviceTileModel>.Failure(error));

        // Act
        var result = await _device.ToDisplay();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Lamp", result.Data.Name);
        Assert.Equal(DeviceTileType.Invalid, result.Data.Tile.Type);
        Assert.Equal(error, result.Data.Error);
    }

    [Fact]
    public async Task TileExceptionIsReportedAsDeviceError()
    {
        // Arrange
        _tile.Setup(x => x.ToDisplay()).Throws<InvalidOperationException>();

        // Act
        var result = await _device.ToDisplay();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(DeviceTileType.Invalid, result.Data.Tile.Type);
        Assert.Equal("FailedToDisplayDevice", result.Data.Error!.Code);
    }
}
