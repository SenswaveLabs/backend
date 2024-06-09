using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.Devices.EndTests.OperationsTests.GetOperation;

[Collection("Base E2E Tests Collection")]
public class GetOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var response = await client.GetAsync($"{_baseOperationsPath}/{operationId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisOperation()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var response = await client.GetAsync($"{_baseOperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotGetNotHisOperation()
    {
        // Arrange
        var stealer = Factory.CreateClient();

        // Act
        await AuthorizeClientAsAdmin(stealer);
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var response = await stealer.GetAsync($"{_baseOperationsPath}/{operationId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}