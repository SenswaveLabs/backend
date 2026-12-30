using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Integration.DataSource.Subscriptions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.DataPoints;

[Trait("Collection", "EndTest")]
public class GetDataPointsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.GetAsync(DataPointsPath(Guid.NewGuid()));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("size=0")]
    [InlineData("size=101")]
    public async Task WrongPageIsRejected(string paging)
    {
        // Arrange
        var client = await AuthorizedUser();

        // Act
        var response = await client.GetAsync($"{DataPointsPath(Guid.NewGuid())}&{paging}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task FriendWhoOnlyDisplaysTheHomeIsForbidden()
    {
        // Arrange
        var (home, _) = await PostHomeWithDataSource();
        await PrepareHomeSharingForAdmin(home, DisplayPrivilege);
        var friend = await AuthorizedAdmin();

        // Act
        var response = await friend.GetAsync(DataPointsPath(home));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Contains("\"AccessDenied\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task FriendWhoManagesTheHomeGetsTheDataPoints()
    {
        // Arrange
        var (home, broker) = await PostHomeWithDataSource();
        var dataPoint = await PrepareSubscribtion(broker, "a");
        await PrepareHomeSharingForAdmin(home, ManagePrivilege);
        var friend = await AuthorizedAdmin();

        // Act
        var data = await GetDataPoints(friend, home);

        // Assert
        AssertDataPoint(Assert.Single(data["items"]!.AsArray())!, dataPoint, "a", broker, null);
    }

    [Fact]
    public async Task OnlyDataPointsThatAnOperationUsesHaveADevice()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var (home, broker) = await PostHomeWithDataSource();
        var firstDevice = await PostDevice(home);
        var secondDevice = await PostDevice(home);
        var free = await PrepareSubscribtion(broker, "a");
        var usedByFirst = await PrepareSubscribtion(broker, "b");
        var usedBySecond = await PrepareSubscribtion(broker, "c");
        var leftover = await PrepareSubscribtion(broker, "d");
        await PostOperation(owner, firstDevice, "b");
        await PostOperation(owner, secondDevice, "c");
        await AddLeftoverDataPoint(firstDevice, leftover);

        // Act
        var data = await GetDataPoints(owner, home);

        // Assert
        Assert.Equal(4, data["totalCount"]!.GetValue<int>());
        Assert.Collection(
            data["items"]!.AsArray(),
            item => AssertDataPoint(item!, free, "a", broker, null),
            item => AssertDataPoint(item!, usedByFirst, "b", broker, firstDevice),
            item => AssertDataPoint(item!, usedBySecond, "c", broker, secondDevice),
            item => AssertDataPoint(item!, leftover, "d", broker, null));
    }

    [Fact]
    public async Task PagesAreOrderedByTopic()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var (home, broker) = await PostHomeWithDataSource();
        foreach (var topic in new[] { "c", "a", "b" })
            await PrepareSubscribtion(broker, topic);

        // Act
        var first = await GetDataPoints(owner, home, "&page=1&size=2");
        var second = await GetDataPoints(owner, home, "&page=2&size=2");

        // Assert
        AssertPage(first, page: 1, pageSize: 2, totalCount: 3, "a", "b");
        AssertPage(second, page: 2, pageSize: 2, totalCount: 3, "c");
    }

    [Fact]
    public async Task HomeWithoutADataSourceGivesAnEmptyPage()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var home = await PostHome();
        var harness = Services.GetRequiredService<ITestHarness>();

        // Act
        var data = await GetDataPoints(owner, home, "&page=2&size=5");

        // Assert
        AssertPage(data, page: 2, pageSize: 5, totalCount: 0);
        Assert.False(await harness.Published.Any<SubscriptionsRequest>(x => x.Context.Message.BrokerId == Guid.Empty));
    }

    [Fact]
    public async Task DataPointsOfAnotherDataSourceAreNotListed()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var (home, broker) = await PostHomeWithDataSource();
        await PrepareSubscribtion(broker, "a");
        await PrepareSubscribtion(await PostBroker(), "b");

        // Act
        var data = await GetDataPoints(owner, home, "&size=100");

        // Assert
        AssertPage(data, page: 1, pageSize: 100, totalCount: 1, "a");
    }

    private static string DataPointsPath(Guid homeId) => $"{Paths.DataPointsPath}?homeId={homeId}";

    private static async Task<JsonObject> GetDataPoints(HttpClient client, Guid homeId, string paging = "")
    {
        var response = await client.GetAsync(DataPointsPath(homeId) + paging);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsObject();
    }

    private static void AssertDataPoint(JsonNode data, Guid id, string topic, Guid dataSourceId, Guid? deviceId)
    {
        Assert.Equal(id, data["id"]!.GetValue<Guid>());
        Assert.Equal(topic, data["topic"]!.GetValue<string>());
        Assert.Equal(dataSourceId, data["dataSourceId"]!.GetValue<Guid>());
        Assert.True(data.AsObject().ContainsKey("deviceId"));
        Assert.Equal(deviceId, data["deviceId"]?.GetValue<Guid>());
    }

    private static void AssertPage(JsonObject data, int page, int pageSize, int totalCount, params string[] topics)
    {
        Assert.Equal(page, data["page"]!.GetValue<int>());
        Assert.Equal(pageSize, data["pageSize"]!.GetValue<int>());
        Assert.Equal(totalCount, data["totalCount"]!.GetValue<int>());
        Assert.Equal(topics, data["items"]!.AsArray().Select(item => item!["topic"]!.GetValue<string>()));
    }

    private static async Task PostOperation(HttpClient client, Guid deviceId, string topic)
    {
        var configuration = new JsonObject { ["jsonNames"] = new JsonArray("value"), ["isJson"] = true };
        var request = RequestFactory.CreatePostOperation(deviceId, "jack", "Boolean", configuration, topic);
        var response = await client.PostAsync(Paths.OperationsPath, request.Serialize());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task<(Guid Home, Guid Broker)> PostHomeWithDataSource()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        return (homeId, brokerId);
    }
}
