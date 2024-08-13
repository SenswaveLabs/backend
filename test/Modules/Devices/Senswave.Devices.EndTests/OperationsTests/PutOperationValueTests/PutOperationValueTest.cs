using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.OperationsTests.PutOperationValueTests;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PutOperationValueTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var putOperation = new PutOperationValueRequest
        {
            Value = ""
        }.Serialize();

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CannotPutOperationIfNotWorkingClient()
    {
        // Arrange
        var client = CreateClient();
        var putOperation = new PutOperationValueRequest
        {
            Value = "false"
        }.Serialize();

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        await AuthorizeClientAsUser(client);
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CannotPutOperationIfNotOwner()
    {
        // Arrange
        var client = CreateClient();
        var putOperation = new PutOperationValueRequest
        {
            Value = "true"
        }.Serialize();

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        await AuthorizeClientAsAdmin(client);
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}