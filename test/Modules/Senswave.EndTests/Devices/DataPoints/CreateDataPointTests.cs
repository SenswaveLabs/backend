using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.DataPoints;

[Trait("Collection", "EndTest")]
public class CreateDataPointTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const int MaxTopicLength = 1024;

    public static TheoryData<string?> WrongTopics =>
    [
        "",
        "$jack",
        "/jack",
        "jack/",
        "jack//1",
        "#",
        "jack/#",
        "jack/+/1",
        "jack/*",
        "jack\n",
        "jack/\0",
        new string('a', MaxTopicLength + 1)
    ];

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var response = await PostDataPoint(client, Guid.NewGuid(), "jack");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(WrongTopics))]
    public async Task WrongTopicIsRejected(string? topic)
    {
        // Arrange
        var owner = await AuthorizedUser();
        var home = await PostHomeWithBroker();

        // Act
        var response = await PostDataPoint(owner, home, topic);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task FriendWhoOnlyDisplaysTheHomeIsForbidden()
    {
        // Arrange
        var home = await PostHomeWithBroker();
        await PrepareHomeSharingForAdmin(home, DisplayPrivilege);
        var friend = await AuthorizedAdmin();

        // Act
        var response = await PostDataPoint(friend, home, "jack");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Contains("\"AccessDenied\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task FriendWhoManagesTheHomeCreatesAFreeDataPoint()
    {
        // Arrange
        var topic = new string('a', MaxTopicLength);
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharingForAdmin(home, ManagePrivilege);
        var friend = await AuthorizedAdmin();

        // Act
        var dataPoint = await CreateDataPoint(friend, home, topic);

        // Assert
        var data = await GetDataPoint(friend, dataPoint);
        Assert.Equal(topic, data["topic"]!.GetValue<string>());
        Assert.Equal(broker, data["dataSourceId"]!.GetValue<Guid>());
        Assert.Null(data["deviceId"]);

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.Null((await context.DataPoints.SingleAsync(x => x.Id == dataPoint)).DeviceId);
    }

    [Fact]
    public async Task TheSameTopicGivesTheSameDataPoint()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var home = await PostHomeWithBroker();

        // Act
        var first = await CreateDataPoint(owner, home, "jack");
        var second = await CreateDataPoint(owner, home, "jack");

        // Assert
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task ExistingDataPointKeepsItsDevice()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var dataPoint = await CreateDataPoint(owner, home, "s/y/z/123/4");
        var link = new JsonObject { ["dataPointId"] = dataPoint };
        await owner.PatchAsync($"{Paths.OperationsPath}/{operation}", link.Serialize());

        // Act
        var second = await CreateDataPoint(owner, home, "s/y/z/123/4");

        // Assert
        Assert.Equal(dataPoint, second);
        Assert.Equal(device, (await GetDataPoint(owner, dataPoint))["deviceId"]!.GetValue<Guid>());
    }

    [Fact]
    public async Task HomeWithoutADataSourceIsNotFound()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var home = await PostHome();

        // Act
        var response = await PostDataPoint(owner, home, "jack");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("\"BrokerNotFound\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task OperationCanUseTheNewDataPoint()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var dataPoint = await CreateDataPoint(owner, home, "jack");
        var link = new JsonObject { ["dataPointId"] = dataPoint };

        // Act
        var response = await owner.PatchAsync($"{Paths.OperationsPath}/{operation}", link.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(device, (await GetDataPoint(owner, dataPoint))["deviceId"]!.GetValue<Guid>());
    }

    private static Task<HttpResponseMessage> PostDataPoint(HttpClient client, Guid homeId, string? topic)
    {
        var request = new JsonObject { ["homeId"] = homeId, ["topic"] = topic };
        return client.PostAsync(Paths.DataPointsPath, request.Serialize());
    }

    private static async Task<Guid> CreateDataPoint(HttpClient client, Guid homeId, string topic)
    {
        var response = await PostDataPoint(client, homeId, topic);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!["id"]!.GetValue<Guid>();
    }

    private static async Task<JsonNode> GetDataPoint(HttpClient client, Guid dataPointId)
        => JsonNode.Parse(await client.GetStringAsync($"{Paths.DataPointsPath}/{dataPointId}"))!;
}
