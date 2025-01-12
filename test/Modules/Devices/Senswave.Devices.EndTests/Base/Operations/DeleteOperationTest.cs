using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Operations;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var homeId = await PostHome();
        var brokerId = await PostBroker();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);

        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserShouldDeleteOperation()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        // Act
        var homeId = await PostHome();
        var brokerId = await PostBroker();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);

        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operationId}");
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, checkExistenceResponse.StatusCode);
    }

    [Fact]
    public async Task ShouldNotDeleteOperationWhenIsConnectedToWidget()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        // Act
        var homeId = await PostHome();
        var brokerId = await PostBroker();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var dashboardId = await PostDashboard(deviceId);
        await PostSwitchWidget(operationId, dashboardId);

        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operationId}");
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operationId}");


        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, checkExistenceResponse.StatusCode);
    }

    [Fact]
    public async Task ShouldNotDeleteNotExistingOperation()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MaliciousCanNotDeleteOperation()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var malicious = CreateClient();
        await AuthorizeClientAsIntruder(malicious);

        // Act
        var homeId = await PostHome();
        var brokerId = await PostBroker();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);

        var response = await malicious.DeleteAsync($"{Paths.OperationsPath}/{operationId}");
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, checkExistenceResponse.StatusCode);
    }

    [Fact]
    public async Task FriendWithManagePrivilegesCanRemoveOperation()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        // Act
        var homeId = await PostHome();
        var brokerId = await PostBroker();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        await PrepareHomeSharingForAdmin(homeId);

        var response = await friend.DeleteAsync($"{Paths.OperationsPath}/{operationId}");
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, checkExistenceResponse.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task FriendWithoutManagePrivilegesCanNotRemoveOperation(string privilege)
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        // Act
        var homeId = await PostHome();
        var brokerId = await PostBroker();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        await PrepareHomeSharingForAdmin(homeId);
        await PrepareDeviceSharing(privilege, deviceId);

        var response = await friend.DeleteAsync($"{Paths.OperationsPath}/{operationId}");
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, checkExistenceResponse.StatusCode);
    }
}