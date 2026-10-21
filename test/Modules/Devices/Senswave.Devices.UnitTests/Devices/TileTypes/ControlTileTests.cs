using System.Text.Json.Nodes;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.UnitTests.Devices.TileTypes;

[Trait("Collection", "UnitTests")]
public class ControlTileTests : BaseTileTest
{
    private static Device Create(DeviceTileType type = DeviceTileType.Slider,
        OperationType operationType = OperationType.Number, double step = 1)
    {
        var operation = new Operation
        {
            Id = Guid.NewGuid(),
            Type = operationType,
            Configuration = operationType == OperationType.Options
                ? JsonNode.Parse("""{"options":[{"name":"Auto","value":"auto"},{"name":"Quiet","value":"quiet"}]}""")!.AsObject()
                : new() { ["min"] = -10, ["max"] = 100 }
        };
        return new Device
        {
            Id = Guid.NewGuid(),
            Tile = new DeviceTile
            {
                Type = type,
                SwitchOperation = operation,
                SwitchOperationId = operation.Id,
                Configuration = type == DeviceTileType.Slider
                    ? new() { ["step"] = step, ["unit"] = "%" } : []
            }
        };
    }

    [Theory]
    [InlineData("Slider", DeviceTileType.Slider)]
    [InlineData("options", DeviceTileType.Options)]
    public void TypeRoundTrips(string name, DeviceTileType expected)
    {
        Assert.Equal(expected, name.ToDeviceTileType());
        Assert.Equal(expected.ToString(), expected.FromDeviceTileType());
    }

    [Theory]
    [InlineData(OperationType.Number, 0)]
    [InlineData(OperationType.Number, 0.5)]
    [InlineData(OperationType.Integer, 1)]
    public async Task SliderAcceptsSupportedSteps(OperationType operationType, double step)
    {
        var tile = deviceTileFactory.Create(Create(operationType: operationType, step: step));
        Assert.True(tile.IsSuccess);
        Assert.True((await tile.Data.Validate()).IsSuccess);
    }

    [Theory]
    [InlineData(OperationType.Number, -1)]
    [InlineData(OperationType.Number, 111)]
    [InlineData(OperationType.Number, 0.00001)]
    [InlineData(OperationType.Integer, 0)]
    [InlineData(OperationType.Integer, 0.5)]
    [InlineData(OperationType.Boolean, 1)]
    public async Task SliderRejectsInvalidConfiguration(OperationType operationType, double step)
    {
        var tile = deviceTileFactory.Create(Create(operationType: operationType, step: step));
        Assert.True(tile.IsSuccess);
        Assert.True((await tile.Data.Validate()).IsFailure);
    }

    [Fact]
    public async Task SliderRejectsCollapsedOrUnboundedRangeAndLongUnit()
    {
        var device = Create();
        device.Tile.SwitchOperation!.Configuration = new() { ["min"] = 0, ["max"] = 0 };
        Assert.True((await deviceTileFactory.Create(device).Data.Validate()).IsFailure);
        device.Tile.SwitchOperation.Configuration = [];
        Assert.True((await deviceTileFactory.Create(device).Data.Validate()).IsFailure);
        device.Tile.SwitchOperation.Configuration = new() { ["min"] = 0, ["max"] = 100 };
        device.Tile.Configuration["unit"] = "meters/s";
        Assert.True((await deviceTileFactory.Create(device).Data.Validate()).IsFailure);
    }

    [Theory]
    [InlineData("0", true)]
    [InlineData("-10", true)]
    [InlineData("100", true)]
    [InlineData("101", false)]
    [InlineData("-11", false)]
    [InlineData("0.5", false)]
    [InlineData("\"10\"", false)]
    [InlineData("true", false)]
    public async Task SliderValidatesActionAndPreservesZero(string json, bool accepted)
    {
        var device = Create();
        var tile = deviceTileFactory.Create(device).Data;
        var result = await tile.Preprocess(JsonNode.Parse(json)!);
        Assert.Equal(accepted, result.IsSuccess);
        if (accepted)
        {
            Assert.Equal(device.Tile.SwitchOperationId, result.Data.OperationId);
            Assert.Equal(JsonNode.Parse(json)!.GetValue<double>(), result.Data.Value.GetValue<double>());
        }
    }

    [Fact]
    public async Task IntegerSliderRejectsFractionsAndAcceptsIntegralJsonNumber()
    {
        var tile = deviceTileFactory.Create(Create(operationType: OperationType.Integer)).Data;
        Assert.True((await tile.Preprocess(JsonNode.Parse("12.5")!)).IsFailure);
        Assert.True((await tile.Preprocess(JsonNode.Parse("12.0")!)).IsSuccess);
    }

    [Fact]
    public void SliderDisplaysLatestValueAndOperationRangeWithoutPersistingRuntime()
    {
        var device = Create();
        device.Tile.SwitchOperation!.Values =
        [
            new() { Value = 99, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) },
            new() { Value = 0, ProcessedAtUtc = DateTime.UtcNow }
        ];
        var tile = deviceTileFactory.Create(device).Data;
        var display = tile.ToDisplay().Data;
        Assert.Equal(0, display.Value!.GetValue<int>());
        Assert.Equal(-10, display.Configuration!["range"]!["min"]!.GetValue<double>());
        Assert.Equal(100, display.Configuration["range"]!["max"]!.GetValue<double>());
        Assert.Equal("%", display.Configuration["unit"]!.GetValue<string>());
        Assert.Null(tile.AsEntity().Configuration["range"]);
    }

    [Fact]
    public async Task OptionsExposeNamesAndValidateActionsAgainstTheOperation()
    {
        var device = Create(DeviceTileType.Options, OperationType.Options);
        var tile = deviceTileFactory.Create(device).Data;
        Assert.True((await tile.Validate()).IsSuccess);
        Assert.Equal("Auto", tile.ToDisplay().Data.Configuration!["options"]![0]!.GetValue<string>());
        Assert.Null(tile.ToDisplay().Data.Value);
        Assert.True((await tile.Preprocess(JsonValue.Create("Auto")!)).IsSuccess);
        Assert.True((await tile.Preprocess(JsonValue.Create("auto")!)).IsFailure);
        Assert.True((await tile.Preprocess(JsonValue.Create("Unknown")!)).IsFailure);
        Assert.True((await tile.Preprocess(JsonValue.Create(0)!)).IsFailure);
        device.Tile.SwitchOperation!.Values = [new() { Value = "Quiet", ProcessedAtUtc = DateTime.UtcNow }];
        Assert.Equal("Quiet", tile.ToDisplay().Data.Value!.GetValue<string>());
        Assert.Empty(tile.AsEntity().Configuration);
    }

    [Fact]
    public async Task OptionsRejectWrongOperationAndEmptyChoices()
    {
        Assert.True((await deviceTileFactory.Create(Create(DeviceTileType.Options)).Data.Validate()).IsFailure);
        var device = Create(DeviceTileType.Options, OperationType.Options);
        device.Tile.SwitchOperation!.Configuration = new() { ["options"] = new JsonArray() };
        Assert.True((await deviceTileFactory.Create(device).Data.Validate()).IsFailure);
    }

    [Theory]
    [InlineData(DeviceTileType.Slider)]
    [InlineData(DeviceTileType.Options)]
    public void MissingOperationFailsSafely(DeviceTileType type)
    {
        var device = Create(type);
        device.Tile.SwitchOperation = null;
        Assert.True(deviceTileFactory.Create(device).IsFailure);
    }
}
