using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.Integration.DataSource.Events;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.MqttEndTests.DataSources.Clients;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class StartClientTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task ClientIsStarting()
    {
        // Arrange
        var client = CreateClient();
        var request = RequestFactory.CreateStartClient(
            username: Factory.GetMqttProvider().Username,
            password: Factory.GetMqttProvider().Password).Serialize();

        using var scope = Factory.Server.Services.CreateScope();
        var clientService = Services.GetRequiredService<IClientService>();
        var testHarness = scope.ServiceProvider.GetRequiredService<ITestHarness>()!;

        // Act
        await testHarness.Start();

        var brokerId = await PostMqttBroker();
        await AuthorizeClientAsUser(client);

        var response = await client.PostAsync(Paths.ClientsPath(brokerId), request);

        var getClient = clientService.GetClient(brokerId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(getClient.IsSuccess);
        Assert.True(await testHarness.Published.Any<Integration.DataSource.BrokerConnection.Start.StartClientRequest>());
        Assert.True(await testHarness.Published.Any<DataSourceSessionChangedEvent>(x =>
            x.Context.Message.DataSourceId == brokerId
            && x.Context.Message.OwnerId != Guid.Empty
            && x.Context.Message.Change == DataSourceSessionChange.Created));

        await StopBrokerClientInternal(brokerId);
    }

    [Fact]
    public async Task ClientFailsToStartAndIsNotAddedToList()
    {
        // Arrange
        var client = CreateClient();
        var request = RequestFactory.CreateStartClient(
            username: Factory.GetMqttProvider().Username,
            password: Factory.GetMqttProvider().Password + Factory.GetMqttProvider().Password).Serialize();

        using var scope = Factory.Server.Services.CreateScope();
        var clientService = Services.GetRequiredService<IClientService>();
        var testHarness = scope.ServiceProvider.GetRequiredService<ITestHarness>()!;

        // Act
        await testHarness.Start();

        var brokerId = await PostMqttBroker();
        await AuthorizeClientAsUser(client);

        var response = await client.PostAsync(Paths.ClientsPath(brokerId), request);

        var getClient = clientService.GetClient(brokerId);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(getClient.IsFailure);
        Assert.True(await testHarness.Published.Any<Integration.DataSource.BrokerConnection.Start.StartClientRequest>());

        var created = testHarness.Published
            .Select<DataSourceSessionChangedEvent>(x =>
                x.Context.Message.DataSourceId == brokerId
                && x.Context.Message.Change == DataSourceSessionChange.Created)
            .Single();
        Assert.True(await testHarness.Published.Any<DataSourceSessionChangedEvent>(x =>
            x.Context.Message.DataSourceId == brokerId
            && x.Context.Message.SessionId == created.Context.Message.SessionId
            && x.Context.Message.Change == DataSourceSessionChange.Finished));

        await StopBrokerClientInternal(brokerId);
    }
}
