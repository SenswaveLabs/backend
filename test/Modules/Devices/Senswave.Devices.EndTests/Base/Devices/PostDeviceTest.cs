using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Devices;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateClient();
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
        var malicious = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var request = CreateExampleRequest(home, "Freezer300");

        // Act
        await AuthorizeClientAsAdmin(malicious);
        var response = await malicious.PostAsync(_baseDevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanAddDevice()
    {
        // Arrange
        var client = CreateClient();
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
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var request = CreateExampleRequest(home, "Freezer" + Guid.NewGuid().ToString()[..10]);

        // Act
        await AuthorizeClientAsUser(client);
        var successAdd = await client.PostAsync(_baseDevicesPath, request.Serialize());
        var refuseToAdd = await client.PostAsync(_baseDevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, successAdd.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, refuseToAdd.StatusCode);
    }

    [Fact]
    public async Task UserWithManagePrivilegeCanPostDevice()
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharingForAdmin(home, _managePrivilege);
        var request = CreateExampleRequest(home, "Freezer" + Guid.NewGuid().ToString()[..10]);

        // Act
        var response = await friend.PostAsync(_baseDevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task UserWithGetPrivilegeCanNotPostDevice()
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharingForAdmin(home, _displayPrivilege);
        var request = CreateExampleRequest(home, "Freezer" + Guid.NewGuid().ToString()[..10]);

        // Act
        var response = await friend.PostAsync(_baseDevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static PostDeviceRequest CreateExampleRequest(Guid homeId, string name)
        => new()
        {
            HomeId = homeId,
            Icon = "default-icon",
            Name = name
        };
}