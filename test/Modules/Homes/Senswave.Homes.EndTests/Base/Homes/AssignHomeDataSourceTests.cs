using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Homes.EndTests.Base.Homes;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class AssignHomeDataSourceTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var request = new PutHomeBrokerRequest()
        {
            BrokerId = Guid.NewGuid()
        }.Serialize();

        // Act
        var homeId = await PostHome();
        var response = await client.PutAsync($"{Paths.HomesPath}/{homeId}/datasource", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorks()
    {
        // Arrange
        var client = CreateClient();
        var request = new PutHomeBrokerRequest()
        {
            BrokerId = Guid.NewGuid()
        }.Serialize();

        // Act
        var homeId = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{Paths.HomesPath}/{homeId}/datasource", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPutBrokerForHome()
    {
        // Arrange
        var client = CreateClient();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        var request = new PutHomeBrokerRequest()
        {
            BrokerId = brokerId
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{ Paths.HomesPath}/{homeId}/datasource", request);
        var response1 = await client.GetAsync($"{ Paths.HomesPath}/{homeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response1.StatusCode);

        var content = await response1.Content.ReadAsStringAsync();
        var home = JsonSerializer.Deserialize<GetHomeResponse>(content);

        Assert.NotNull(home);
        Assert.Equal(brokerId, home!.DataSourceId);
    }

    [Fact]
    public async Task FriendCannotPutBrokerForHome()
    {
        // Arrange
        var client = CreateClient();
        var brokerId = await PostBroker();
        var request = new PutHomeBrokerRequest()
        {
            BrokerId = brokerId
        }.Serialize();

        // Act
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, "Manage");
        await AuthorizeClientAsAdmin(client);
        var response = await client.PutAsync($"{ Paths.HomesPath}/{homeId}/datasource", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotChangeDataSourceForHomeIfDevicesAvailable()
    {
        // Arrange
        var client = CreateClient();

        var homeId = await PostHome();
        await PutBrokerForHome(homeId);
        var brokerId = await PostBroker();
        var request = new PutHomeBrokerRequest()
        {
            BrokerId = brokerId
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{ Paths.HomesPath}/{homeId}/datasource", request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotAssignNewDataSourceIfAlreadyAssigned()
    {
        // Arrange
        var client = CreateClient();

        var homeId = await PostHome();
        var broker = await PostBroker();
        var newBroker = await PostBroker();
        var request = new PutHomeBrokerRequest()
        {
            BrokerId = broker
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{Paths.HomesPath}/{homeId}/datasource", request.Serialize());

        request.BrokerId = newBroker;
        var overrideResponse = await client.PutAsync($"{Paths.HomesPath}/{homeId}/datasource", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, overrideResponse.StatusCode);
    }
}
