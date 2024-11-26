using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DashboardsTests.GetDashboard;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetDashboardTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);

        var response = await client.GetAsync($"{_baseDashboardsPath}/{dashboard}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDashboard()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);

        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDashboardsPath}/{dashboard}");
        await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }

    [Theory]
    [MemberData(nameof(GetDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanGetDevice(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { device }, new List<string> { privilege }));
        
        // Act
        var response = await friend.GetAsync($"{_baseDashboardsPath}/{dashboard}");
        await response.Content.ReadAsStringAsync();
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
}
