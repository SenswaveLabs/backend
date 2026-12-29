using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using System.Text.Json.Nodes;

namespace Senswave.MqttEndTests.Homes.Homes;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class GetHomeDataSourceStateMqttTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task EachHomeHasStateOfItsOwnBroker()
    {
        // Arrange
        var client = CreateClient();
        var startedBroker = await PostMqttBroker();
        var startedHome = await PostAndPutBrokerForHome(startedBroker);
        var notStartedHome = await PostAndPutBrokerForHome(await AddUnreachableBroker(startedBroker));
        await StartBrokerClient(startedBroker);
        await AuthorizeClientAsUser(client);

        // Act
        var startedState = await ReadState(startedHome);
        var notStartedState = await ReadState(notStartedHome);

        // Assert
        Assert.Equal("Working", startedState);
        Assert.Equal("NotStarted", notStartedState);

        // Cleanup
        await StopBrokerClientInternal(startedBroker);

        async Task<string> ReadState(Guid homeId)
        {
            var response = await client.GetAsync($"{Paths.HomesPath}/{homeId}/datasource/state");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return JsonNode.Parse(await response.Content.ReadAsStringAsync())!["state"]!.GetValue<string>();
        }
    }

    /// <summary>
    /// Saves the broker directly, because the API accepts only a broker that it can connect to.
    /// </summary>
    private async Task<Guid> AddUnreachableBroker(Guid ownersOtherBroker)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        var ownerId = await context.Brokers
            .Where(x => x.Id == ownersOtherBroker)
            .Select(x => x.OwnerId)
            .SingleAsync();
        var broker = new Broker { OwnerId = ownerId, Name = "Unreachable" };
        broker.BrokerInfo.Url = Guid.NewGuid().ToString();
        broker.BrokerInfo.Port = 1883;
        broker.BrokerInfo.ClientName = Guid.NewGuid().ToString();

        context.Brokers.Add(broker);
        await context.SaveChangesAsync();
        return broker.Id;
    }
}
