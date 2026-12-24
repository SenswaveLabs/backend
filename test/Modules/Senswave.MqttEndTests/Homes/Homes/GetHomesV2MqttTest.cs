using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using System.Text.Json.Nodes;

namespace Senswave.MqttEndTests.Homes.Homes;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class GetHomesV2MqttTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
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
        var response = await client.GetAsync($"{Paths.HomesPathV2}?page=1&size=100");
        var homes = JsonNode.Parse(await response.Content.ReadAsStringAsync())!["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Working", StateOf(startedHome));
        Assert.Equal("NotStarted", StateOf(notStartedHome));

        // Cleanup
        await StopBrokerClientInternal(startedBroker);

        string StateOf(Guid homeId) => homes
            .Single(home => home!["id"]!.GetValue<Guid>() == homeId)!["dataSource"]!["state"]!.GetValue<string>();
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
