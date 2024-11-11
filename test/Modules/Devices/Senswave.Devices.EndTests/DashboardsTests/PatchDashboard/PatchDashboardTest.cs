using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DashboardsTests.PatchDashboard;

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
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPatchDashboard()
    {
        // TODO: Fix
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
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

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
        var response = await malicious.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CanNotChangeDeviceIfWidgetExists()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        var operation = await PostBooleanOperation(device);
        await PostSwitchWidget(operation, dashboard);

        var anotherDevice = await PostDevice(home);

        var request = ToRequest(anotherDevice);

        // Act
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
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
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());
        var wrongResponse = await user.PatchAsync($"{_baseDashboardsPath}/{dashboardWithTheSameName}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrongResponse.StatusCode);
    }

    [Fact]
    public async Task WidgetPositionOutOfRange()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        var operation = await PostBooleanOperation(device);
        await PostSwitchWidget(operation, dashboard, x: 3);

        var anotherDevice = await PostDevice(home);

        var request = ToRequest(anotherDevice);

        // Act
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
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
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { device }, new List<string> { privilege }));
        
        var request = ToRequest(device);

        // Act
        var response = await friend.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [InlineData(_getPrivilege)]
    [InlineData(_invokePrivilege)]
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
        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { device }, new List<string> { privilege }));
        
        var request = ToRequest(device);

        // Act
        var response = await friend.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    

    private static PatchDashboardTestDto ToRequest(Guid deviceId) => new()
    {
        DeviceId = deviceId,

        Name = Guid.NewGuid().ToString(),
        Icon = Guid.NewGuid().ToString(),

        Columns = 3
    };
}