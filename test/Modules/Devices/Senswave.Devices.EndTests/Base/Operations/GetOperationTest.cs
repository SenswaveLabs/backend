using Senswave.Homes.Domain.Homes.Entities;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Operations;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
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
        var operationId = await PostBooleanOperation(deviceId);
        var response = await client.GetAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisOperation()
    {
        // Arrange
        var client = CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var response = await client.GetAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotGetNotHisOperation()
    {
        // Arrange
        var stealer = CreateClient();

        // Act
        await AuthorizeClientAsAdmin(stealer);
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var response = await stealer.GetAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(GetDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanGetOperation(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, deviceId);

        // Act
        var response = await friend.GetAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

}