using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Devices;

[Trait("Collection", "EndTest")]
public class GetDeviceV2Tests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, deviceId) = await Arrange();

        // Act
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/{deviceId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanGetDeviceV2()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (home, deviceId) = await Arrange();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/{deviceId}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseContent)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(deviceId, jsonNode["id"]!.GetValue<Guid>());
        Assert.Equal(home, jsonNode["home"]!["id"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(jsonNode["home"]!["name"]!.GetValue<string>()));
        Assert.True(jsonNode["home"]!["permissions"]!["owns"]!.GetValue<bool>());
        Assert.True(jsonNode["home"]!["permissions"]!["manages"]!.GetValue<bool>());
        Assert.Null(jsonNode["room"]);
        Assert.True(jsonNode["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(jsonNode["permissions"]!["owns"]!.GetValue<bool>());
        Assert.Equal("Default", jsonNode["tile"]!["type"]!.GetValue<string>());
        Assert.Null(jsonNode["tile"]!["operationId"]);
        Assert.Equal("Default", jsonNode["presence"]!["type"]!.GetValue<string>());
        Assert.Null(jsonNode["presence"]!["operationId"]);
    }

    [Fact]
    public async Task OwnerGetsDeviceV2WithRoomRelation()
    {
        var homeId = await PostHomeWithBroker();
        var roomId = await PostRoom(homeId, "Office");
        var deviceId = await PostDevice(homeId, roomId);
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var response = await client.GetAsync($"{Paths.DevicesPathV2}/{deviceId}");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(roomId, data["room"]!["id"]!.GetValue<Guid>());
        Assert.Equal("Office", data["room"]!["name"]!.GetValue<string>());
        Assert.Equal(homeId, data["home"]!["id"]!.GetValue<Guid>());
    }

    [Fact]
    public async Task TileAndPresenceMatchVersionOne()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, deviceId) = await Arrange();
        var tileOperation = await PostNumberOperation(deviceId);
        var presenceOperation = await PostBooleanOperation(deviceId);
        await PatchDeviceWithDisplayTile(deviceId, tileOperation, new JsonObject { ["unit"] = "°C" });
        await PatchDeviceWithBooleanPresence(deviceId, presenceOperation);

        // Act
        await AuthorizeClientAsUser(client);
        var v1 = JsonNode.Parse(await client.GetStringAsync($"{Paths.DevicesPath}/{deviceId}"))!;
        var v2 = JsonNode.Parse(await client.GetStringAsync($"{Paths.DevicesPathV2}/{deviceId}"))!;

        // Assert
        Assert.Equal("Display", v2["tile"]!["type"]!.GetValue<string>());
        Assert.Equal(tileOperation.ToString(), v2["tile"]!["displayableOperationId"]!.GetValue<string>());
        Assert.Equal("BooleanOperation", v2["presence"]!["type"]!.GetValue<string>());
        Assert.Equal(presenceOperation.ToString(), v2["presence"]!["operationId"]!.GetValue<string>());
        Assert.True(JsonNode.DeepEquals(v1["tile"], v2["tile"]));
        Assert.True(JsonNode.DeepEquals(v1["presence"], v2["presence"]));
    }

    [Fact]
    public async Task IntruderHasNoAccessToDeviceV2()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, deviceId) = await Arrange();

        // Act
        await AuthorizeClientAsIntruder(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/{deviceId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<(Guid homeId, Guid deviceId)> Arrange()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);

        return (home, deviceId);
    }

    [Fact]
    public async Task UnknownDeviceReturnsNotFound()
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var response = await client.GetAsync($"{Paths.DevicesPathV2}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
