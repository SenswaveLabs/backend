using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.ShareDevices.PostDeviceSharing;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostDeviceSharingsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();

        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = _displayPrivilege,
            DeviceId = device
        };

        // Act
        var response = await client.PostAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanCreateSharingForFriend()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();

        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = _displayPrivilege,
            DeviceId = device
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task HomeMustBeShared()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();

        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = _displayPrivilege,
            DeviceId = device
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IntruderCannotCreateDeviceSharing()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();

        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = _displayPrivilege,
            DeviceId = device
        };

        // Act
        await AuthorizeClientAsIntruder(client);
        var response = await client.PostAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(DevicePrivileges))]
    public async Task FriendCannotCreateDeviceSharing(string privilages)
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharing(home);
        var device = await PostDevice(home);
        await PrepareDeviceSharing(_managePrivilege, device);

        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = "intruder@gmail.com",
            SharingType = privilages,
            DeviceId = device
        };

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}