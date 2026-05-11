using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.TileTypes;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;

namespace Senswave.Devices.UnitTests.Devices.TileTypes.Default;

[Trait("Collection", "UnitTests")]
public class ValidationTests
{
    private readonly DeviceTileFactory _factory;

    public ValidationTests()
    {
        var operationFactory = new OperationFactory(
            new Mock<ILogger<IOperation>>().Object,
            new Mock<ILogger<OperationFactory>>().Object);

        _factory = new DeviceTileFactory(
            operationFactory,
            new Mock<ILogger<DeviceTileFactory>>().Object,
            new Mock<ILogger<IDeviceTile>>().Object);
    }

    [Fact]
    public async Task Validate_ReturnsSuccess()
    {
        var device = new Device
        {
            Tile = new DeviceTile { Type = DeviceTileType.Default }
        };

        var tileResult = _factory.Create(device);

        Assert.True(tileResult.IsSuccess);
        var result = await tileResult.Data.Validate();
        Assert.True(result.IsSuccess);
    }
}
