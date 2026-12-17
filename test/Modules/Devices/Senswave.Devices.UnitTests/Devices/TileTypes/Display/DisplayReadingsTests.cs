using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Devices.TileTypes.Display;

[Trait("Collection", "UnitTests")]
public class DisplayReadingsTests : BaseDisplayTileTests
{
    private Device WithReading(OperationType type = OperationType.Number)
    {
        var device = NumberDisplayDevice(unit: "°C");
        device.Tile.DisplayableOperation!.Id = Guid.NewGuid();
        device.Tile.DisplayableOperation.Name = "Temperature";
        var reading = new Operation { Id = Guid.NewGuid(), Type = type, Name = "Humidity", DeviceId = device.Id };
        device.Operations.Add(reading);
        device.Tile.Configuration["readings"] = new JsonArray(new JsonObject
        {
            ["operationId"] = reading.Id,
            ["unit"] = "%"
        });
        return device;
    }

    [Theory]
    [InlineData(OperationType.Number)]
    [InlineData(OperationType.Integer)]
    [InlineData(OperationType.Boolean)]
    public async Task AcceptsNativeNumericAndBooleanReadings(OperationType type)
    {
        var tile = deviceTileFactory.Create(WithReading(type));
        Assert.True(tile.IsSuccess);
        Assert.True((await tile.Data.Validate()).IsSuccess);
    }

    [Fact]
    public async Task AcceptsEightAdditionalReadingsAndFieldLengthBoundaries()
    {
        var device = WithReading();
        device.Tile.Configuration["label"] = new string('x', 64);
        device.Tile.Configuration["unit"] = "12345";
        var readings = device.Tile.Configuration["readings"]!.AsArray();
        readings[0]!["label"] = new string('x', 64);
        readings[0]!["unit"] = "12345";
        for (var index = 1; index < 8; index++)
        {
            var operation = new Operation { Id = Guid.NewGuid(), Type = OperationType.Integer };
            device.Operations.Add(operation);
            readings.Add(new JsonObject { ["operationId"] = operation.Id, ["unit"] = "" });
        }
        Assert.True((await deviceTileFactory.Create(device).Data.Validate()).IsSuccess);
    }

    [Theory]
    [InlineData(OperationType.Text)]
    [InlineData(OperationType.Options)]
    [InlineData(OperationType.HexColor)]
    public async Task RejectsUnsupportedReadingTypes(OperationType type)
    {
        Assert.True((await deviceTileFactory.Create(WithReading(type)).Data.Validate()).IsFailure);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("primary")]
    [InlineData("duplicate")]
    [InlineData("too-many")]
    [InlineData("label")]
    [InlineData("reading-label")]
    [InlineData("unit")]
    [InlineData("reading-unit")]
    [InlineData("null-reading")]
    [InlineData("null-readings")]
    public async Task RejectsInvalidConfiguration(string invalid)
    {
        var device = WithReading();
        var configuration = device.Tile.Configuration;
        var readings = configuration["readings"]!.AsArray();
        switch (invalid)
        {
            case "missing": readings[0]!["operationId"] = Guid.NewGuid(); break;
            case "primary": readings[0]!["operationId"] = device.Tile.DisplayableOperation!.Id; break;
            case "duplicate": readings.Add(readings[0]!.DeepClone()); break;
            case "too-many":
                for (var index = 1; index < 9; index++)
                {
                    var operation = new Operation { Id = Guid.NewGuid(), Type = OperationType.Number };
                    device.Operations.Add(operation);
                    readings.Add(new JsonObject { ["operationId"] = operation.Id, ["unit"] = "" });
                }
                break;
            case "label": configuration["label"] = new string('x', 65); break;
            case "reading-label": readings[0]!["label"] = new string('x', 65); break;
            case "unit": configuration["unit"] = "meters/s"; break;
            case "reading-unit": readings[0]!["unit"] = "meters/s"; break;
            case "null-reading": readings.Add(null); break;
            case "null-readings": configuration["readings"] = null; break;
        }
        var tile = deviceTileFactory.Create(device);
        Assert.True(tile.IsFailure || (await tile.Data.Validate()).IsFailure);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"readings\":{}}")]
    [InlineData(/*lang=json,strict*/ "{\"readings\":[{\"operationId\":\"bad-guid\"}]}")]
    [InlineData(/*lang=json,strict*/ "{\"readings\":[{\"operationId\":4}]}")]
    [InlineData(/*lang=json,strict*/ "{\"label\":4}")]
    public void RejectsMalformedConfigurationAsValidation(string json)
    {
        var device = WithReading();
        device.Tile.Configuration = JsonNode.Parse(json)!.AsObject();
        var tile = deviceTileFactory.Create(device);
        Assert.True(tile.IsFailure);
        Assert.Contains(tile.Errors, error => error.Code == "InvalidDeviceTileConfiguration");
    }

    [Fact]
    public void DisplaysLatestNativeValuesAndDefaultLabelsWithoutPersistingRuntimeFields()
    {
        var device = WithReading(OperationType.Boolean);
        device.Tile.DisplayableOperation!.Values = [new() { Value = 0, ProcessedAtUtc = DateTime.UtcNow }];
        var operation = device.Operations[0];
        operation.Values =
        [
            new() { Value = true, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) },
            new() { Value = false, ProcessedAtUtc = DateTime.UtcNow }
        ];
        device.Tile.Configuration["operationType"] = "Text";
        var submitted = device.Tile.Configuration["readings"]![0]!;
        submitted["value"] = 999;
        submitted["operationType"] = "Text";
        var tile = deviceTileFactory.Create(device).Data;
        var display = tile.ToDisplay().Data;
        Assert.Equal(0, display.Value!.GetValue<int>());
        Assert.Equal("Temperature", display.Configuration!["label"]!.GetValue<string>());
        Assert.Equal("Number", display.Configuration["operationType"]!.GetValue<string>());
        var reading = display.Configuration["readings"]![0]!;
        Assert.Equal("Humidity", reading["label"]!.GetValue<string>());
        Assert.Equal("%", reading["unit"]!.GetValue<string>());
        Assert.Equal("Boolean", reading["operationType"]!.GetValue<string>());
        Assert.False(reading["value"]!.GetValue<bool>());
        var persisted = tile.AsEntity().Configuration;
        Assert.Null(persisted["operationType"]);
        Assert.Null(persisted["readings"]![0]!["value"]);
        Assert.Null(persisted["readings"]![0]!["operationType"]);
    }

    [Theory]
    [InlineData(OperationType.Number, "0")]
    [InlineData(OperationType.Integer, "0")]
    [InlineData(OperationType.Boolean, "false")]
    [InlineData(OperationType.Boolean, "true")]
    public void PreservesPrimaryAndAdditionalScalarValues(OperationType type, string json)
    {
        var device = WithReading(type);
        device.Tile.DisplayableOperation!.Type = type;
        device.Tile.DisplayableOperation.Values.Add(new() { Value = JsonNode.Parse(json)! });
        device.Operations[0].Values.Add(new() { Value = JsonNode.Parse(json)! });
        var display = deviceTileFactory.Create(device).Data.ToDisplay().Data;
        Assert.Equal(json, display.Value!.ToJsonString());
        Assert.Equal(json, display.Configuration!["readings"]![0]!["value"]!.ToJsonString());
    }

    [Fact]
    public async Task BooleanPrimaryIsReadOnlyAndRetainsItsTypeWithoutValues()
    {
        var device = WithReading();
        device.Tile.DisplayableOperation!.Type = OperationType.Boolean;
        var tile = deviceTileFactory.Create(device).Data;
        Assert.True((await tile.Validate()).IsSuccess);
        var display = tile.ToDisplay().Data;
        Assert.Null(display.Value);
        Assert.Equal("Boolean", display.Configuration!["operationType"]!.GetValue<string>());
        Assert.Null(display.Configuration["readings"]![0]!["value"]);
        Assert.True((await tile.Preprocess(JsonValue.Create(true)!)).IsFailure);
    }
}
