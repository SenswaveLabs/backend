using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Widgets;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteWidgetTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        var arrangedIds = await Arrange();

        // Act
        var result = await client.DeleteAsync($"{Paths.WidgetsPath}/{arrangedIds["widget"]}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, result.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteWidget()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        var arrangedGuids = await Arrange();

        // Act
        var result = await client.DeleteAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");
        var getResults = await client.GetAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResults.StatusCode);
    }

    [Fact]
    public async Task OperationAndDashboardShouldNotBeDeletedAfterWidgetDeletion()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        var arrangedGuids = await Arrange();

        // Act
        var result = await client.DeleteAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");
        var getResult = await client.GetAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");

        var operationResult =
            await client.GetAsync($"{Paths.OperationsPath}/{arrangedGuids["operation"]}");
        var dashboardResult =
            await client.GetAsync($"{Paths.DashboardsPath}/{arrangedGuids["dashboard"]}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResult.StatusCode);
        Assert.Equal(HttpStatusCode.OK, operationResult.StatusCode);
        Assert.Equal(HttpStatusCode.OK, dashboardResult.StatusCode);
    }

    [Fact]
    public async Task MaliciousCanNotDeleteWidget()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var malicious = CreateClient();
        await AuthorizeClientAsAdmin(malicious);

        var arrangedGuids = await Arrange();

        // Act
        var result = await malicious.DeleteAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");
        var getResults = await client.GetAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResults.StatusCode);
    }

    [Fact]
    public async Task CanNotDeleteNotExistingWidget()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        var arrangedGuids = await Arrange();

        // Act
        var result = await client.DeleteAsync($"{Paths.WidgetsPath}/{Guid.NewGuid()}");
        var getResults = await client.GetAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResults.StatusCode);
    }

    [Fact]
    public async Task FreindWithManagePrivilegesCanRemoveWidget()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var arrangedGuids = await Arrange();
        await PrepareHomeSharingForAdmin(arrangedGuids["home"]);

        // Act
        var result = await friend.DeleteAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");
        var getResults = await client.GetAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResults.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task FreindWithoutManagePrivilegesCanNotRemoveWidget(string privilege)
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var arrangedGuids = await Arrange();
        await PrepareHomeSharingForAdmin(arrangedGuids["home"]);
        await PrepareDeviceSharing(privilege, arrangedGuids["device"]);

        // Act
        var result = await friend.DeleteAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");
        var getResults = await client.GetAsync($"{Paths.WidgetsPath}/{arrangedGuids["widget"]}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResults.StatusCode);
    }

    private async Task<Dictionary<string, Guid>> Arrange()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var operation = await PostBooleanOperation(device);
        var widget = await PostSwitchWidget(operation, dashboard);

        return new Dictionary<string, Guid>
        {
            { "widget", widget }, {"dashboard", dashboard}, {"operation", operation}, {"device", device}, {"home", home}
        };
    }
}