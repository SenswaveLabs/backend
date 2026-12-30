using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.DataPoints;

[Trait("Collection", "EndTest")]
public class GetDataPointTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.GetAsync(DataPointPath(Guid.NewGuid()));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task MissingDataPointIsNotFound()
    {
        // Arrange
        var client = await AuthorizedUser();

        // Act
        var response = await client.GetAsync(DataPointPath(Guid.NewGuid()));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("\"DataPointNotFound\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task DataPointOfADataSourceWithoutAHomeIsNotFound()
    {
        // Arrange
        var client = await AuthorizedUser();
        var dataPoint = await PrepareSubscribtion(await PostBroker());

        // Act
        var response = await client.GetAsync(DataPointPath(dataPoint));
        var missingResponse = await client.GetAsync(DataPointPath(Guid.NewGuid()));

        // Assert
        await NoAccessAssertions.AssertSameNotFound(missingResponse, response);
    }

    [Fact]
    public async Task OwnerSeesTheDeviceOnlyWhenItUsesTheDataPoint()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var (_, broker, device, dataPoint, topic) = await TestInitialize();

        // Act
        var free = await GetDataPoint(owner, dataPoint);
        await UseDataPoint(device, dataPoint);
        var used = await GetDataPoint(owner, dataPoint);

        // Assert
        AssertDataPoint(free, dataPoint, topic, broker, null);
        AssertDataPoint(used, dataPoint, topic, broker, device);
    }

    [Theory]
    [MemberData(nameof(DisplayDevicePrivileges))]
    public async Task FriendWithDisplayOfTheDeviceCanGetAUsedDataPoint(string privilege)
    {
        // Arrange
        var (home, broker, device, dataPoint, topic) = await TestInitialize();
        await UseDataPoint(device, dataPoint);
        await PrepareHomeSharingForAdmin(home, DisplayPrivilege);
        await PrepareDeviceSharing(privilege, device);
        var friend = await AuthorizedAdmin();

        // Act
        var data = await GetDataPoint(friend, dataPoint);

        // Assert
        AssertDataPoint(data, dataPoint, topic, broker, device);
    }

    [Fact]
    public async Task FriendWhoManagesTheHomeCanGetAFreeDataPoint()
    {
        // Arrange
        var (home, broker, _, dataPoint, topic) = await TestInitialize();
        await PrepareHomeSharingForAdmin(home, ManagePrivilege);
        var friend = await AuthorizedAdmin();

        // Act
        var data = await GetDataPoint(friend, dataPoint);

        // Assert
        AssertDataPoint(data, dataPoint, topic, broker, null);
    }

    [Fact]
    public async Task FriendWhoOnlyDisplaysTheHomeCanNotGetAFreeDataPoint()
    {
        // Arrange
        var (home, _, _, dataPoint, _) = await TestInitialize();
        await PrepareHomeSharingForAdmin(home, DisplayPrivilege);
        var friend = await AuthorizedAdmin();

        // Act
        var response = await friend.GetAsync(DataPointPath(dataPoint));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Contains("\"AccessDenied\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task DataPointWithoutOperationsHasNoDevice()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var (_, broker, device, dataPoint, topic) = await TestInitialize();
        await AddLeftoverDataPoint(device, dataPoint);

        // Act
        var data = await GetDataPoint(owner, dataPoint);

        // Assert
        AssertDataPoint(data, dataPoint, topic, broker, null);
    }

    [Fact]
    public async Task FriendWhoOnlyDisplaysTheHomeCanNotGetADataPointWithoutOperations()
    {
        // Arrange
        var (home, _, device, dataPoint, _) = await TestInitialize();
        await AddLeftoverDataPoint(device, dataPoint);
        await PrepareHomeSharingForAdmin(home, DisplayPrivilege);
        var friend = await AuthorizedAdmin();

        // Act
        var response = await friend.GetAsync(DataPointPath(dataPoint));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Contains("\"AccessDenied\"", await response.Content.ReadAsStringAsync());
    }

    private static string DataPointPath(Guid dataPointId) => $"{Paths.DataPointsPath}/{dataPointId}";

    private static async Task<JsonObject> GetDataPoint(HttpClient client, Guid dataPointId)
    {
        var response = await client.GetAsync(DataPointPath(dataPointId));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsObject();
    }

    private static void AssertDataPoint(JsonObject data, Guid id, string topic, Guid dataSourceId, Guid? deviceId)
    {
        Assert.Equal(id, data["id"]!.GetValue<Guid>());
        Assert.Equal(topic, data["topic"]!.GetValue<string>());
        Assert.Equal(dataSourceId, data["dataSourceId"]!.GetValue<Guid>());
        Assert.True(data.ContainsKey("deviceId"));
        Assert.Equal(deviceId, data["deviceId"]?.GetValue<Guid>());
    }

    private async Task UseDataPoint(Guid deviceId, Guid dataPointId)
    {
        var client = await AuthorizedUser();
        var operationId = await PostBooleanOperation(deviceId);
        var relink = new JsonObject { ["dataPointId"] = dataPointId };
        var response = await client.PatchAsync($"{Paths.OperationsPath}/{operationId}", relink.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private async Task<(Guid Home, Guid Broker, Guid Device, Guid DataPoint, string Topic)> TestInitialize()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var topic = $"test/{Guid.NewGuid()}";
        var dataPointId = await PrepareSubscribtion(brokerId, topic);
        return (homeId, brokerId, deviceId, dataPointId, topic);
    }
}
