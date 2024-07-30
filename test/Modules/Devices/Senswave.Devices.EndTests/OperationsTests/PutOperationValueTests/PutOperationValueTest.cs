using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.OperationsTests.PutOperationValueTests;

//TODO: Fix tests
[Collection("Base E2E Tests Collection")]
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
}
