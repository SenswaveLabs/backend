using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.PublishMessage;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.Devices.EndTests.OperationsTests.PutOperationValueTests;

[Collection("Mqtt E2E Tests Collection")]
public class PutOperationValueMqttTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task OwnerCanPutOperationAndFiresEvents()
    {
        // Arrange
        var client = CreateClient();

        var putOperation = new PutOperationValueRequest
        {
            Value = "true"
        }.Serialize();

        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();

        // Act
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);


        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        await AuthorizeClientAsUser(client);
        await testHarrness.Start();
        var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<MessageOperationProcessedEvent>().Any());

        StopBrokerClientInternal(broker);
        await testHarrness.Stop();
    }
}
