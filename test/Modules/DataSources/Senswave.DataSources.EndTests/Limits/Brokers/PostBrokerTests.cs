using Senswave.TestInfrastructure.TestEnvironments.Limit;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Limits.Brokers;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitEndTests")]
public class PostBrokerTests(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task LimitationWorks()
    {
        // Arrange
        var client = CreateClient();
        var limit = LimitTestEnvironment.BrokerOptions.Limits.Brokers;

        // Act
        await CleanBrokers();
        await AuthorizeClientAsUser(client);

        for (int i = 0; i < limit; i++)
        {
            await PostBroker();
        }

        var response = await PostBrokerNoChecks();

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
