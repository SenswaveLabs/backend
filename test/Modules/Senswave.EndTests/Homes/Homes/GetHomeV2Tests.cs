using Moq;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Homes.Homes;

[Trait("Collection", "EndTest")]
public class GetHomeV2Tests(WorkingClientProxyEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<WorkingClientProxyEnvironment>
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var home = await PostHome();
        var client = CreateUnauthorizedClient();

        // Act
        var response = await client.GetAsync($"{Paths.HomesPathV2}/{home}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerGetsHomeWithoutAskingTheWorker()
    {
        // Arrange
        var home = await PostHome();
        var room = await PostRoom(home);
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        factory.Proxy.Invocations.Clear();

        // Act
        var response = await client.GetAsync($"{Paths.HomesPathV2}/{home}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        Assert.Equal(home, body["id"]!.GetValue<Guid>());
        Assert.Equal(room, Assert.Single(body["rooms"]!.AsArray())!["id"]!.GetValue<Guid>());
        Assert.True(body["permissions"]!["owns"]!.GetValue<bool>());
        Assert.True(body["permissions"]!["manages"]!.GetValue<bool>());
        var dataSource = Assert.Single(body["dataSources"]!.AsArray())!;
        Assert.Equal(broker, dataSource["id"]!.GetValue<Guid>());
        Assert.NotEmpty(dataSource["name"]!.GetValue<string>());
        Assert.False(dataSource.AsObject().ContainsKey("state"));
        factory.Proxy.Verify(
            x => x.ClientStates(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HomeWithoutDataSourceHasAnEmptyList()
    {
        // Arrange
        var home = await PostHome();
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        // Act
        var response = await client.GetAsync($"{Paths.HomesPathV2}/{home}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(JsonNode.Parse(await response.Content.ReadAsStringAsync())!["dataSources"]!.AsArray());
    }

    [Theory]
    [InlineData("Display", false)]
    [InlineData("Manage", true)]
    public async Task FriendGetsHomeWithMatchingPermissions(string privilege, bool manages)
    {
        // Arrange
        var home = await PostHome();
        await PrepareHomeSharingForAdmin(home, privilege);
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        // Act
        var response = await friend.GetAsync($"{Paths.HomesPathV2}/{home}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var permissions = JsonNode.Parse(await response.Content.ReadAsStringAsync())!["permissions"]!;
        Assert.False(permissions["owns"]!.GetValue<bool>());
        Assert.Equal(manages, permissions["manages"]!.GetValue<bool>());
    }

    [Fact]
    public async Task StrangerGetsNotFound()
    {
        // Arrange
        var home = await PostHome();
        var stranger = CreateUnauthorizedClient();
        await AuthorizeClientAsIntruder(stranger);

        // Act
        var response = await stranger.GetAsync($"{Paths.HomesPathV2}/{home}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
