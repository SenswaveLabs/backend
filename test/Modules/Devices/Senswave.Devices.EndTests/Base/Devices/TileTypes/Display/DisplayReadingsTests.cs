using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Nodes;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Devices.TileTypes.Display;

[Trait("Collection", "EndTest")]
public class DisplayReadingsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task PersistsOnlyConfigurationAndDisplaysLatestReadingsInV1AndV2()
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var primary = await PostNumberOperation(deviceId);
        var additional = await PostBooleanOperation(deviceId);
        var configuration = new JsonObject
        {
            ["label"] = "Temperature", ["unit"] = "°C", ["operationType"] = "Text",
            ["readings"] = new JsonArray(new JsonObject
            {
                ["operationId"] = additional, ["label"] = "Motion", ["unit"] = "",
                ["value"] = true, ["operationType"] = "Text"
            })
        };
        var response = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}",
            RequestFactory.CreateAssignOperationToDevice(type: "Display", displayableOperationId: primary.ToString(),
                configuration: configuration).Serialize());
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var tile = await context.DeviceTiles.AsNoTracking().FirstAsync(item => item.DeviceId == deviceId);
        Assert.Null(tile.Configuration["operationType"]);
        Assert.Null(tile.Configuration["readings"]![0]!["value"]);
        Assert.Null(tile.Configuration["readings"]![0]!["operationType"]);
        var operation = await context.Operations.FirstAsync(item => item.Id == additional);
        operation.Values.Add(new() { Value = true, ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) });
        operation.Values.Add(new() { Value = false, ProcessedAtUtc = DateTime.UtcNow });
        await context.SaveChangesAsync();

        foreach (var path in new[]
        {
            $"{Paths.DevicesPath}/{deviceId}/display",
            $"{Paths.DevicesPath}/display?homeId={home}",
            $"{Paths.DevicesPathV2}/display?homeId={home}"
        })
        {
            var display = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.OK, display.StatusCode);
            var json = JsonNode.Parse(await display.Content.ReadAsStringAsync())!;
            var device = json["items"] is JsonArray items ? items[0]! : json;
            var reading = device["tile"]!["configuration"]!["readings"]![0]!;
            Assert.Equal("Motion", reading["label"]!.GetValue<string>());
            Assert.Equal("Boolean", reading["operationType"]!.GetValue<string>());
            Assert.False(reading["value"]!.GetValue<bool>());
        }

        var repository = scope.ServiceProvider.GetRequiredService<IDeviceQueryRepository>();
        Assert.Equal(deviceId, (await repository.GetDeviceByOperationsIfTileOperationAction([additional], default))!.Id);
        Assert.Equal(deviceId, (await repository.GetDeviceByOperationsIfTileOperationAction([primary], default))!.Id);
    }

    [Theory]
    [InlineData("malformed-guid")]
    [InlineData("foreign")]
    [InlineData("primary")]
    [InlineData("duplicate")]
    [InlineData("label")]
    [InlineData("unit")]
    public async Task InvalidReadingsReturn400WithoutReplacingTile(string invalid)
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var primary = await PostNumberOperation(deviceId);
        var additional = await PostBooleanOperation(deviceId);
        var reading = new JsonObject { ["operationId"] = additional, ["unit"] = "" };
        var readings = new JsonArray(reading);
        var configuration = new JsonObject { ["readings"] = readings };
        switch (invalid)
        {
            case "malformed-guid": reading["operationId"] = "bad-guid"; break;
            case "foreign": reading["operationId"] = await PostBooleanOperation(await PostDevice(home)); break;
            case "primary": reading["operationId"] = primary; break;
            case "duplicate": readings.Add(reading.DeepClone()); break;
            case "label": reading["label"] = new string('x', 65); break;
            case "unit": reading["unit"] = "meters/s"; break;
        }
        var response = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}",
            RequestFactory.CreateAssignOperationToDevice(type: "Display", displayableOperationId: primary.ToString(),
                configuration: configuration).Serialize());
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var get = await client.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        var json = JsonNode.Parse(await get.Content.ReadAsStringAsync())!;
        Assert.Equal("Default", json["tile"]!["type"]!.GetValue<string>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CannotDeletePrimaryOrAdditionalReadingUntilUnassigned(bool deletePrimary)
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var primary = await PostNumberOperation(deviceId);
        var additional = await PostBooleanOperation(deviceId);
        var configuration = new JsonObject
        {
            ["readings"] = new JsonArray(new JsonObject { ["operationId"] = additional, ["unit"] = "" })
        };
        var assign = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}",
            RequestFactory.CreateAssignOperationToDevice(type: "Display", displayableOperationId: primary.ToString(),
                configuration: configuration).Serialize());
        Assert.Equal(HttpStatusCode.NoContent, assign.StatusCode);
        var operationId = deletePrimary ? primary : additional;
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operationId}");
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var display = await client.GetAsync($"{Paths.DevicesPath}/{deviceId}/display");
        Assert.Equal(HttpStatusCode.OK, display.StatusCode);
    }
}
