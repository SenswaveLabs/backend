using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.Integration.DataSource.Events;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.DataSources.EndTests.Mqtt.Brokers;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class DeleteBrokerV2Tests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(15);

    [Fact]
    public async Task StopsRunningClientAndDeletesBroker()
    {
        // Arrange
        var client = CreateClient();
        var clientService = Services.GetRequiredService<IClientService>();
        var broker = await PostMqttBroker();
        await StartBrokerClient(broker);
        await AuthorizeClientAsUser(client);

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPathV2}/{broker}");
        var getResponse = await client.GetAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        Assert.True(clientService.GetClient(broker).IsFailure);
    }

    [Fact]
    public async Task DataSourceDeletedEventStopsClientStartedDuringDelete()
    {
        // Arrange
        var clientService = Services.GetRequiredService<IClientService>();
        var broker = await PostMqttBroker();
        await StartBrokerClient(broker);

        // Act
        await Services.GetRequiredService<IBus>().Publish(new DataSourceDeletedEvent { BrokerId = broker });

        // Assert
        var deadline = DateTime.UtcNow + StopTimeout;

        while (DateTime.UtcNow < deadline && clientService.GetClient(broker).IsSuccess)
            await Task.Delay(TimeSpan.FromMilliseconds(200));

        Assert.True(clientService.GetClient(broker).IsFailure);
    }
}
