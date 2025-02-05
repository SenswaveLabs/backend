using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Dashbaords;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DisplayDashboardTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync($"{Paths.DashboardsPath}/{Guid.NewGuid()}/display");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDisplayDashboard()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DashboardsPath}/{dashboard}/display");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }

    //TODO: To implement with put widget on grid dashbaord
    //[Theory]
    //[MemberData(nameof(GetDevicePrivileges))]
    //public async Task FriendCanDisplayDashboard(string privilege)
    //{
    //    // Arrange
    //    var friend = CreateClient();
    //    await AuthorizeClientAsAdmin(friend);


    //    var home = await PostHomeWithBroker();
    //    var device = await PostDevice(home);
    //    await PostDashboard(device);
    //    await PostDashboard(device);
    //    await PrepareHomeSharingForAdmin(home, _displayPrivilege);
    //    await PrepareDeviceSharing(privilege, device);

    //    // Act
    //    var response = await friend.GetAsync($"{Paths.DashboardsPath}/display?deviceId={device}");
    //    var responseContent = await response.Content.ReadAsStringAsync();
    //    var items = JsonSerializer.Deserialize<DashboardListDto>(responseContent) ?? new();

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //    Assert.NotNull(response.Content);
    //    Assert.Equal(2, items.Dashboards.Count());
    //}
}
