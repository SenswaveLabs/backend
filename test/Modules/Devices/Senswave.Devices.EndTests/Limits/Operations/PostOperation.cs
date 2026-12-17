using Senswave.TestInfrastructure.TestEnvironments.Limit;

namespace Senswave.Devices.EndTests.Limits.Operations;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class PostOperation(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task LimitationWorks()
    {
        // Arrange
        await CleanDevices();
        var client = CreateClient();
        var limit = LimitTestEnvironment.DevicesOptions.Limits.OperationsPerDevice;
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);

        // Act
        for (var i = 0; i < limit; i++)
        {
            await PostBooleanOperation(device, "testTopic");
        }

        await AuthorizeClientAsUser(client);
        var rejectedTopic = Guid.NewGuid().ToString();
        var response = await PostBooleanOperationNoChecks(device, rejectedTopic);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.DoesNotContain("Subscribtion", responseContent);
        Assert.False(await SubscriptionExists(rejectedTopic));
    }
}
