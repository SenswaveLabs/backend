using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.TestInfrastructure.ContainerFixtures;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Clients.StartClient;


[Collection("Mqtt E2E Tests Collection")]
public class StartClientMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    //TODO
    //[Fact]
    //public async Task ClientIsStarting()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var request = new StartClientRequest()
    //    {
    //        Password = RabbitMqContainerFixture.Username,
    //        Username = RabbitMqContainerFixture.Password
    //    }.Serialize();

    //    using var scope = Factory.Server.Services.CreateScope();
    //    var clientService = Services.GetRequiredService<IClientService>();
    //    var testHarness = scope.ServiceProvider.GetRequiredService<ITestHarness>()!;

    //    // Act
    //    await testHarness.Start();

    //    var broker = await PostBroker();
    //    await AuthorizeClientAsUser(client);

    //    var response = await client.PostAsync($"{_baseConnectionPath}/{broker}", request);

    //    var getClient = clientService.GetClient(broker);

    //    // Assert
    //    Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    //    Assert.True(getClient.IsSuccess);
    //    Assert.True(await testHarness.Published.Any<Integration.DataSource.BrokerConnection.Start.StartClientRequest>());

    //    StopBrokerClient(broker);
    //}
}
