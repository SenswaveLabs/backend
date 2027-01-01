using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.MqttEndTests.DataSources.Brokers;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class DeleteBroker(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task DeletingWorkingBrokerStopsItsClient()
    {
        // Arrange
        var client = CreateClient();
        var connectionService = Services.GetRequiredService<IClientService>();

        // Act
        var id = await PostMqttBroker();
        await StartBrokerClient(id);

        await AuthorizeClientAsUser(client);
        var firstConnectionResult = connectionService.GetClient(id);
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{id}");

        var secondConnectionResult = connectionService.GetClient(id);

        // Assert
        Assert.True(firstConnectionResult.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(secondConnectionResult.IsFailure);
    }
}
