using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Devices;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Devices.TileTypes;

[Trait("Collection", "EndTest")]
public class ControlTileTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Theory]
    [InlineData("Slider")]
    [InlineData("Options")]
    public async Task AssignReadDisplayAndReset(string type)
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = type == "Slider" ? await PostNumberRangedOperation(deviceId) : await PostOptionsOperation(deviceId);
        var configuration = type == "Slider" ? new JsonObject { ["step"] = 1, ["unit"] = "%" } : null;
        var response = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}",
            RequestFactory.CreateAssignOperationToDevice(operationId.ToString(), type, configuration: configuration).Serialize());
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var get = await client.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        var device = JsonSerializer.Deserialize<GetDeviceResponse>(await get.Content.ReadAsStringAsync());
        Assert.Equal(type, device!.Tile.Type);
        Assert.Equal(operationId.ToString(), device.Tile.OperationId);
        var display = await client.GetAsync($"{Paths.DevicesPath}/{deviceId}/display");
        Assert.Equal(HttpStatusCode.OK, display.StatusCode);
        var content = JsonNode.Parse(await display.Content.ReadAsStringAsync())!;
        Assert.Equal(type, content["tile"]!["type"]!.GetValue<string>());
        Assert.NotNull(content["tile"]!["configuration"]![type == "Slider" ? "range" : "options"]);

        var reset = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}",
            RequestFactory.CreateAssignOperationToDevice(type: "Default").Serialize());
        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        get = await client.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        device = JsonSerializer.Deserialize<GetDeviceResponse>(await get.Content.ReadAsStringAsync());
        Assert.Equal("Default", device!.Tile.Type);
        Assert.Null(device.Tile.OperationId);
    }

    [Theory]
    [InlineData("Slider")]
    [InlineData("Options")]
    public async Task RejectWrongTypeAndAnotherDevicesOperation(string type)
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var wrongType = await PostBooleanOperation(deviceId);
        var response = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}",
            RequestFactory.CreateAssignOperationToDevice(wrongType.ToString(), type).Serialize());
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var anotherDevice = await PostDevice(home);
        var foreignOperation = type == "Slider" ? await PostNumberRangedOperation(anotherDevice) : await PostOptionsOperation(anotherDevice);
        response = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}",
            RequestFactory.CreateAssignOperationToDevice(foreignOperation.ToString(), type).Serialize());
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0.00000001)]
    public async Task InvalidSliderConfigurationDoesNotReplaceExistingTile(double step)
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostNumberRangedOperation(deviceId);
        var response = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}",
            RequestFactory.CreateAssignOperationToDevice(operationId.ToString(), "Slider",
                configuration: new() { ["step"] = step }).Serialize());
        Assert.NotEqual(HttpStatusCode.NoContent, response.StatusCode);
        var get = await client.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        var device = JsonSerializer.Deserialize<GetDeviceResponse>(await get.Content.ReadAsStringAsync());
        Assert.Equal("Default", device!.Tile.Type);
    }
}
