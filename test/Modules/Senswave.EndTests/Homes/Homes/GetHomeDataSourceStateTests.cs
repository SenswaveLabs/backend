using Moq;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Homes.Homes;

[Trait("Collection", "EndTest")]
public class GetHomeDataSourceStateTests(WorkingClientProxyEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<WorkingClientProxyEnvironment>
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var home = await PostHome();
        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.GetAsync(StatePath(home));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerGetsState()
    {
        // Arrange
        var (home, broker) = await PostHomeAndBroker();
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        // Act
        var response = await client.GetAsync(StatePath(home));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        Assert.Equal("Working", body["state"]!.GetValue<string>());
        var dataSource = Assert.Single(body["dataSources"]!.AsArray())!;
        Assert.Equal(broker, dataSource["id"]!.GetValue<Guid>());
        Assert.Equal("Working", dataSource["state"]!.GetValue<string>());
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task FriendGetsState(string privilege)
    {
        // Arrange
        var (home, _) = await PostHomeAndBroker();
        await PrepareHomeSharingForAdmin(home, privilege);
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        // Act
        var response = await friend.GetAsync(StatePath(home));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task StrangerGetsNotFound()
    {
        // Arrange
        var (home, _) = await PostHomeAndBroker();
        var stranger = CreateUnauthorizedClient();
        await AuthorizeClientAsIntruder(stranger);

        // Act
        var response = await stranger.GetAsync(StatePath(home));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task HomeWithoutDataSourceGetsAnEmptyList()
    {
        // Arrange
        var home = await PostHome();
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        // Act
        var response = await client.GetAsync(StatePath(home));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        Assert.Equal("Empty", body["state"]!.GetValue<string>());
        Assert.Empty(body["dataSources"]!.AsArray());
    }

    [Fact]
    public async Task StateIsEmptyWhenTheWorkerDoesNotAnswer()
    {
        // Arrange
        var (home, broker) = await PostHomeAndBroker();
        factory.Proxy
            .Setup(x => x.ClientStates(
                It.Is<IReadOnlyCollection<Guid>>(ids => ids.Contains(broker)),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The worker does not answer."));
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        // Act
        var response = await client.GetAsync(StatePath(home));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        Assert.Equal("Empty", body["state"]!.GetValue<string>());
        var dataSource = Assert.Single(body["dataSources"]!.AsArray())!;
        Assert.Equal(broker, dataSource["id"]!.GetValue<Guid>());
        Assert.Equal("Empty", dataSource["state"]!.GetValue<string>());
    }

    private static string StatePath(Guid home) => $"{Paths.HomesPath}/{home}/datasource/state";

    private async Task<(Guid Home, Guid Broker)> PostHomeAndBroker()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        return (home, broker);
    }
}
