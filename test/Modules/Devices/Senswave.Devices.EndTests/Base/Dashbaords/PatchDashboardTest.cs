using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.EndTests.Models;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Dashbaords;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PatchDashboardTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateClient();

        var home = await PostHome();

        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var request = ToRequest(device);

        // Act
        var response = await user.PatchAsync($"{Paths.DashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPatchDashboard()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        var request = ToRequest(device);

        // Act
        var response = await user.PatchAsync($"{Paths.DashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task MaliciousUserCanNotPatchDashboard()
    {
        // Arrange
        var malicious = CreateClient();
        await AuthorizeClientAsAdmin(malicious);
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        var request = ToRequest(device);

        // Act
        var response = await malicious.PatchAsync($"{Paths.DashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NameOfDashboardAlreadyUsed()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var dashboardWithTheSameName = await PostDashboard(device);

        var request = ToRequest(device);

        // Act
        var response = await user.PatchAsync($"{Paths.DashboardsPath}/{dashboard}", request.Serialize());
        var wrongResponse = await user.PatchAsync($"{Paths.DashboardsPath}/{dashboardWithTheSameName}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrongResponse.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanPatchDashboard(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        var request = ToRequest(device);

        // Act
        var response = await friend.PatchAsync($"{Paths.DashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task UserWithNonProperPrivilegeCanNotPatchDashboard(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        var request = ToRequest(device);

        // Act
        var response = await friend.PatchAsync($"{Paths.DashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }


    private static PatchDashboardTestDto ToRequest(Guid deviceId) => new()
    {
        DeviceId = deviceId,

        Name = Guid.NewGuid().ToString(),
        Icon = Guid.NewGuid().ToString(),
    };
}