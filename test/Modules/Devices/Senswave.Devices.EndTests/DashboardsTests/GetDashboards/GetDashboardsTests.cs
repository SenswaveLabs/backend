using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DashboardsTests.GetDashboards;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetDashboardsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        await PostDashboard(deviceId);

        var response = await client.GetAsync($"{_baseDashboardsPath}?deviceId={deviceId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDashboards()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        await PostDashboard(deviceId);
        await PostDashboard(deviceId);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDashboardsPath}?deviceId={deviceId}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);

        var items = JsonSerializer.Deserialize<DashboardListDto>(responseContent) ?? new();
        Assert.True(items.Dashboards.Count() == 2);
    }

    [Theory]
    [MemberData(nameof(GetDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanGetDashboards(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        await PostDashboard(deviceId);
        await PostDashboard(deviceId);
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId }, new List<string> { privilege }));
        
        // Act
        var response = await friend.GetAsync($"{_baseDashboardsPath}?deviceId={deviceId}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);

        var items = JsonSerializer.Deserialize<DashboardListDto>(responseContent) ?? new();
        Assert.True(items.Dashboards.Count() == 2);
    }
    
}
