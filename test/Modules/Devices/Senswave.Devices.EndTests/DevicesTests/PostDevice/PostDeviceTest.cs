using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using Senswave.TestInfrastructure.TestFixtures.Models;

namespace Senswave.Devices.EndTests.DevicesTests.PostDevice;

[Collection("Base E2E Tests Collection")]
public class PostDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = Factory.CreateClient();
        var homeId = await PostHome();
        var request = CreateExampleRequest(homeId, "Freezer300");

        // Act
        var response = await client.PostAsync(_baseDevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotCreateDeviceToNotHisHome()
    {
        // Arrange
        var malicious = Factory.CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var request = CreateExampleRequest(home, "Freezer300");

        // Act
        await AuthorizeClientAsAdmin(malicious);
        var response = await malicious.PostAsync(_baseDevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanAddDevice()
    {
        // Arrange
        var client = Factory.CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var request = CreateExampleRequest(home, "Freezer" + Guid.NewGuid().ToString()[..10]);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseDevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotAddDeviceWithTheSameName()
    {
        var client = Factory.CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var request = CreateExampleRequest(home, "Freezer" +  Guid.NewGuid().ToString()[..10]);

        // Act
        await AuthorizeClientAsUser(client);
        var successAdd = await client.PostAsync(_baseDevicesPath, request.Serialize());
        var refuseToAdd = await client.PostAsync(_baseDevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, successAdd.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, refuseToAdd.StatusCode);
    }

    private static PostDeviceRequest CreateExampleRequest(Guid homeId, string name)
        => new()
        {
            HomeId = homeId,
            Icon = "default-icon",
            Name = name
        };
}