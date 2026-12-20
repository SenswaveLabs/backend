using Senswave.TestInfrastructure.TestEnvironments.Limit;

namespace Senswave.EndTests.Devices.Limits.Devices;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class PostDevice(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task LimitationWorks()
    {
        // Arrange
        await CleanDevices();
        var client = CreateClient();
        var limit = LimitTestEnvironment.DevicesOptions.Limits.DevicesPerHome;
        var home = await PostHomeWithBroker();

        // Act
        await AuthorizeClientAsUser(client);

        for (var i = 0; i < limit; i++)
        {
            await PostDevice(home);
        }

        var response = await PostDeviceNoChecks(home);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
