using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Operations;

[Trait("Collection", "EndTest")]
public class GetDataPointsTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static string DataPointsPath(Guid deviceId) => $"{Paths.DevicesPath}/{deviceId}/datapoints";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);

        // Act
        var response = await client.GetAsync(DataPointsPath(device));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task StrangerCanNotGetDataPoints()
    {
        // Arrange
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var stranger = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(stranger);

        // Act
        var response = await stranger.GetAsync(DataPointsPath(device));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task OwnerGetsDataPointsWithUsage()
    {
        // Arrange
        var (device, operation, topicA, topicB, topicC) = await ArrangeHomeWithDataPoints();
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        // Act
        var response = await client.GetAsync(DataPointsPath(device));
        var dataPoints = await ReadDataPoints(response);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, dataPoints.Count);

        var a = FindByTopic(dataPoints, topicA);
        Assert.Equal("ThisDevice", a["usage"]!.GetValue<string>());
        Assert.Equal([operation], a["operationIds"]!.AsArray().Select(x => x!.GetValue<Guid>()));

        var b = FindByTopic(dataPoints, topicB);
        Assert.Equal("Free", b["usage"]!.GetValue<string>());
        Assert.Empty(b["operationIds"]!.AsArray());

        var c = FindByTopic(dataPoints, topicC);
        Assert.Equal("OtherDevice", c["usage"]!.GetValue<string>());
        Assert.Empty(c["operationIds"]!.AsArray());
    }

    [Fact]
    public async Task HomeWithoutDataSourceReturnsEmptyList()
    {
        // Arrange
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        await RemoveHomeDataSourceDirectly(home);

        // Act
        var response = await client.GetAsync(DataPointsPath(device));
        var dataPoints = await ReadDataPoints(response);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(dataPoints);
    }

    [Fact]
    public async Task HomeManagerCanGetDataPoints()
    {
        // Arrange
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        await PrepareHomeSharingForAdmin(home);
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        // Act
        var response = await friend.GetAsync(DataPointsPath(device));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<(Guid Device, Guid Operation, string TopicA, string TopicB, string TopicC)> ArrangeHomeWithDataPoints()
    {
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var otherDevice = await PostDevice(home);

        var topicA = $"test/{Guid.NewGuid()}";
        var topicB = $"test/{Guid.NewGuid()}";
        var topicC = $"test/{Guid.NewGuid()}";

        var operation = await Tests.PostBooleanOperation(Factory.CreateClient(), device, true, topicA);
        await PrepareSubscribtion(broker, topicB);
        await Tests.PostBooleanOperation(Factory.CreateClient(), otherDevice, true, topicC);

        return (device, operation, topicA, topicB, topicC);
    }

    // The API does not unassign the data source of a home with devices, but deleting a broker can.
    private async Task RemoveHomeDataSourceDirectly(Guid homeId)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        await context.DataSourceReferences
            .Where(x => x.HomeId == homeId)
            .ExecuteDeleteAsync();
    }

    private static async Task<JsonArray> ReadDataPoints(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        var json = JsonSerializer.Deserialize<JsonObject>(content);
        return json!["dataPoints"]!.AsArray();
    }

    private static JsonNode FindByTopic(JsonArray dataPoints, string topic)
        => dataPoints.Single(x => x!["topic"]!.GetValue<string>() == topic)!;
}
