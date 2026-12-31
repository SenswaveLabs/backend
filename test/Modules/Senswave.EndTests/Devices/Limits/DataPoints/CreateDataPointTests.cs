using Senswave.TestInfrastructure.TestEnvironments.Limit;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Limits.DataPoints;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class CreateDataPointTests(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task LimitOfTheDataSourceIsReturned()
    {
        // Arrange
        await CleanDevices();
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithBroker();
        var limit = LimitTestEnvironment.BrokerOptions.Limits.BrokerSubscribtions;

        for (var i = 0; i < limit; i++)
            Assert.Equal(HttpStatusCode.Created, (await PostDataPoint(client, home, $"jack/{i}")).StatusCode);

        // Act
        var response = await PostDataPoint(client, home, "jack/rejected");

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("\"MaximalNumberOfSubscribtions\"", await response.Content.ReadAsStringAsync());
    }

    private static Task<HttpResponseMessage> PostDataPoint(HttpClient client, Guid homeId, string topic)
    {
        var request = new JsonObject { ["homeId"] = homeId, ["topic"] = topic };
        return client.PostAsync(Paths.DataPointsPath, request.Serialize());
    }
}
