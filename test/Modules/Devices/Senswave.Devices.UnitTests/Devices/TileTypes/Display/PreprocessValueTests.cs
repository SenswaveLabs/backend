using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.TileTypes;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Devices.TileTypes.Display;

[Trait("Collection", "UnitTests")]
public class PreprocessValueTests
{
    private readonly DeviceTileFactory _factory;

    public PreprocessValueTests()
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
    public async Task Preprocess_ReturnsFailure()
    {
        var device = new Device
        {
            Tile = new DeviceTile
            {
                Type = DeviceTileType.Display,
                DisplayableOperation = new() { Type = OperationType.Number }
            }
        };

        var tileResult = _factory.Create(device);

        Assert.True(tileResult.IsSuccess);
        var result = await tileResult.Data.Preprocess(JsonValue.Create(42.0)!);
        Assert.True(result.IsFailure);
    }
}
