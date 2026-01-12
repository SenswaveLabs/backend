using Senswave.Automations.Api.Features.PutResultToAutomation;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Automations.EndTests.Base;

[Trait("Collection", "EndTest")]
public class PutResultTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var entities = await SetUpTestEntities();

        // Act
        var request = Request(entities.OperationId2, "newValueToSend");
        var response = await client.PutAsync($"{Paths.AutomationResultsPath}/{entities.AutomationId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanPutResultToAutomation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var request = Request(entities.OperationId2, "newValueToSend");
        var response = await client.PutAsync($"{Paths.AutomationResultsPath}/{entities.AutomationId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    private static PutResultRequest Request(Guid operationId, string value) => new()
    {
        OperationId = operationId,
        Value = value
    };
}