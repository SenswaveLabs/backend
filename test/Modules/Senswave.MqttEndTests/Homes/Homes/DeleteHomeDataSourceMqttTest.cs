using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.DataSources.Infrastructure;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.MqttEndTests.Homes.Homes;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class DeleteHomeDataSourceMqttTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task WorkingClientUnsubscribesFromTheTopicsOfTheHome()
    {
        // Arrange
        var client = await CreateUser();
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var device = await PostDevice(home);
        await PostBooleanOperation(device);
        await PostNumberOperation(device);
        await StartBrokerClient(broker);

        using var scope = Services.CreateScope();
        var topics = await scope.ServiceProvider.GetRequiredService<DataSourcesContext>().Subscribtions
            .Where(x => x.BrokerId == broker)
            .Select(x => x.Topic)
            .ToListAsync();
        var harness = Services.GetRequiredService<ITestHarness>();

        // Act
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{home}/datasource");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotEmpty(topics);
        await Wait.Until(
            () => topics.All(topic => harness.Consumed.Select<UnsubscribeNotifications>()
                .Any(x => x.Context.Message.BrokerId == broker && x.Context.Message.Topic == topic)),
            "the client to unsubscribe from every topic of the home");
        Assert.True(Services.GetRequiredService<IClientService>().GetClient(broker).IsSuccess);
    }
}
