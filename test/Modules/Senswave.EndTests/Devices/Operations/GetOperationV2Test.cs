using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Operations;

[Trait("Collection", "EndTest")]
public class GetOperationV2Test(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, _, _, operation) = await TestInitialize();

        // Act
        var response = await client.GetAsync(OperationPath(operation));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task StrangerCanNotGetOperation()
    {
        // Arrange
        var stranger = await AuthorizedAdmin();
        var (_, _, _, operation) = await TestInitialize();

        // Act
        var response = await stranger.GetAsync(OperationPath(operation));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(DisplayDevicePrivileges))]
    public async Task FriendWithDisplayCanGetOperation(string privilege)
    {
        // Arrange
        var (home, _, device, operation) = await TestInitialize();
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);
        var friend = await AuthorizedAdmin();

        // Act
        var response = await friend.GetAsync(OperationPath(operation));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task OperationReturnsItsDataPointInsteadOfTheTopic()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, broker, _, operation) = await TestInitialize();
        var subscription = await Tests.PostSubscribtion(CreateUnauthorizedClient(), broker);
        var relink = new JsonObject { ["dataPointId"] = subscription };
        var relinkResponse = await client.PatchAsync($"{Paths.OperationsPath}/{operation}", relink.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, relinkResponse.StatusCode);

        // Act
        var data = await GetOperation(client, operation);

        // Assert
        Assert.Equal(operation, data["id"]!.GetValue<Guid>());
        Assert.NotEmpty(data["name"]!.GetValue<string>());
        Assert.Equal("Boolean", data["type"]!.GetValue<string>());
        Assert.True(data["configuration"]!["isJson"]!.GetValue<bool>());
        Assert.Equal(subscription, data["dataPointId"]!.GetValue<Guid>());
        Assert.False(data.ContainsKey("topic"));
    }

    [Fact]
    public async Task UnlinkedOperationHasNoDataPoint()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, operation) = await TestInitialize();
        await UnlinkOperation(operation);

        // Act
        var data = await GetOperation(client, operation);

        // Assert
        Assert.True(data.ContainsKey("dataPointId"));
        Assert.Null(data["dataPointId"]);
    }

    private static string OperationPath(Guid operationId) => $"{Paths.OperationsPathV2}/{operationId}";

    private static async Task<JsonObject> GetOperation(HttpClient client, Guid operationId)
    {
        var response = await client.GetAsync(OperationPath(operationId));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsObject();
    }

    private async Task<(Guid Home, Guid Broker, Guid Device, Guid Operation)> TestInitialize()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        return (homeId, brokerId, deviceId, operationId);
    }
}
