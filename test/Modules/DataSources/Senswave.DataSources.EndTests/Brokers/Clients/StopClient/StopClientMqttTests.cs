using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Stop;
using Senswave.TestInfrastructure.ContainerFixtures;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using Xunit;

namespace Senswave.DataSources.EndTests.Brokers.Clients.StopClient;

[Collection("Mqtt E2E Tests Collection")]
public class StopClientMqttTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    //TODO: FIX or change mqtt broker
    //[Fact]
    //public async Task OwnerCanStopConnection()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var startRequest = new StartClientRequest()
    //    {
    //        Password = RabbitMqContainerFixture.Username,
    //        Username = RabbitMqContainerFixture.Password
    //    }.Serialize();
    //    var clientService = Services.GetRequiredService<IClientService>();
    //    var testHarness = Services.GetRequiredService<ITestHarness>()!;

    //    // Act
    //    var brokerId = await PostBroker();
    //    await AuthorizeClientAsUser(client);

    //    await StartBrokerClient(brokerId);

    //    await testHarness.Start();
    //    var stopResponse = await client.DeleteAsync($"{_baseConnectionPath}/{brokerId}");

    //    var currentClient = clientService.GetClient(brokerId);

    //    // Assert
    //    Assert.Equal(HttpStatusCode.NoContent, stopResponse.StatusCode);
    //    Assert.True(currentClient.IsFailure);
    //    Assert.True(await testHarness.Published.Any<StopClientRequest>());
    //}

    //TODO: Test to verify what happens after failing to connect with broker (sessions are off)
}
