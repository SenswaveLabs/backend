using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;
using System.Text.Json.Nodes;

namespace Senswave.Homes.EndTests.Base.Homes;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DisplayHomeTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        // Act
        var response = await client.GetAsync($"{ Paths.HomesPath}/{home}/display");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDisplay()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{ Paths.HomesPath}/{home}/display");
        var responseContent = await response.Content.ReadAsStringAsync();
        var parsingResult = JsonNode.Parse(responseContent)!.AsObject();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("NotStarted", parsingResult["dataSource"]!["state"]!.ToString());
    }

    [Fact]
    public async Task OwnerCanDisplayWithoutDataSource()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.HomesPath}/{home}/display");
        var responseContent = await response.Content.ReadAsStringAsync();
        var parsingResult = JsonNode.Parse(responseContent)!.AsObject();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Null(parsingResult["dataSource"]);
    }

    [Fact]
    public async Task MalciousCanNotDisplay()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        // Act
        await AuthorizeClientAsIntruder(client);
        var response = await client.GetAsync($"{ Paths.HomesPath}/{home}/display");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task FriendCanDisplayHome(string privilege)
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharingForAdmin(home, privilege);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{ Paths.HomesPath}/{home}/display");
        var responseContent = await response.Content.ReadAsStringAsync();
        var parsingResult = JsonNode.Parse(responseContent)!.AsObject();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("NotStarted", parsingResult["dataSource"]!["state"]!.ToString());
    }
}
