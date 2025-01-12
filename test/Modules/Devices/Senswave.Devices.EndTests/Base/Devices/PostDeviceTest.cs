using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.Users.Infrastructure;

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
        var response = await client.PostAsync(Paths.DevicesPath, request.Serialize());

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
        var response = await malicious.PostAsync(Paths.DevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CorrectOwnerSetInDevice()
    {
        // Arrange
        var friend = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharingForAdmin(home);
        var request = CreateExampleRequest(home, "Freezer300")
            .Serialize();

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var usersContext = scope.ServiceProvider.GetRequiredService<UsersContext>();

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.PostAsync(Paths.DevicesPath, request);
        var content = await response.Content.ReadAsStringAsync();
        var deviceIdResponse = JsonSerializer.Deserialize<IdResponse>(content)!;

        var device = await devicesContext.Devices
            .Where(x => x.Id == deviceIdResponse.Id)
            .FirstAsync();

        var admin = await usersContext.Users
            .Where(x => x.Email == "admin@gmail.com")
            .FirstAsync();

        var user = await usersContext.Users
            .Where(x => x.Email == "user@gmail.com")
            .FirstAsync();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotEqual(admin.Id, device.HomeOwnerId);
        Assert.Equal(user.Id, device.HomeOwnerId);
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
        var response = await client.PostAsync(Paths.DevicesPath, request.Serialize());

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
        var successAdd = await client.PostAsync(Paths.DevicesPath, request.Serialize());
        var refuseToAdd = await client.PostAsync(Paths.DevicesPath, request.Serialize());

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
        var response = await friend.PostAsync(Paths.DevicesPath, request.Serialize());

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
        var response = await friend.PostAsync(Paths.DevicesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static PostDeviceRequest CreateExampleRequest(Guid homeId, string name) => new()
    {
        HomeId = homeId,
        Icon = "default-icon",
        Name = name
    };
}