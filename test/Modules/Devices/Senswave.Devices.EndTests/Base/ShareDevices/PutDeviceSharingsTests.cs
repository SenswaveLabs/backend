using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.ShareDevices;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PutDeviceSharingsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();

        await PutBrokerForHome(broker, home);
        await PrepareHomeSharingForAdmin(home);
        var device = await PostDevice(home);
        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = _displayPrivilege,
            DeviceId = device
        };

        // Act
        var response = await client.PutAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanOverriderSharing()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        var broker = await PostBroker();

        await PutBrokerForHome(broker, home);
        await PrepareHomeSharingForAdmin(home);
        var device = await PostDevice(home);
        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = _displayPrivilege,
            DeviceId = device
        };

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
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
        var response = await client.PutAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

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
        await PrepareHomeSharingForAdmin(home);
        var device = await PostDevice(home);
        var request = new PostDeviceSharingsRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = _displayPrivilege,
            DeviceId = device
        };

        // Act
        await AuthorizeClientAsIntruder(client);
        var response = await client.PutAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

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
        await PrepareHomeSharingForAdmin(home);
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
        var response = await client.PutAsync($"{Paths.DevicesPath}/sharings", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}