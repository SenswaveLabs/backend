using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.PublishMessage;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.Devices.EndTests.OperationsTests.PutOperationValueTests;

[Collection("Mqtt E2E Tests Collection")]
public class PutOperationValueMqttTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    //TODO
    //[Fact]
    //public async Task OwnerCanPutOperationAndFiresEvents()
    //{
    //    // Arrange
    //    var client = CreateClient();

    //    var putOperation = new PutOperationValueRequest
    //    {
    //        Value = "true"
    //    }.Serialize();

    //    var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
    //    var clients = Services.GetRequiredService<IClientService>();

    //    // Act
    //    var broker = await PostBroker();
    //    var home = await PostAndPutBrokerForHome(broker);
    //    var deviceId = await PostDevice(home);
    //    var operationId = await PostBooleanOperation(deviceId);


    //    await StartBrokerClient(broker); 
    //    var connection = clients.GetClient(broker);

    //    await AuthorizeClientAsUser(client);
    //    //await testHarrness.Start();
    //    var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

    //    // Assert
    //    Assert.True(connection.IsSuccess);
    //    Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    //    Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
    //    Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
    //    Assert.True(testHarrness.Consumed.Select<MessageOperationProcessedEvent>().Any());

    //    StopBrokerClient(broker);
    //}

    //[Fact]
    //public Task OwnerCanPutOperationAndReceivesResponseOnApproperiateTopic()
    //{
    //TODO: As well as sending on mqtt topic and seeing what happens in application
    //// Arrange
    //var client = CreateClient();

    //    var putOperation = new PutOperationValueRequest
    //    {
    //        Value = "true"
    //    }.Serialize();

    //    using var scope = Factory.Server.Services.CreateScope();
    //    var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
    //    var context = scope.ServiceProvider.GetRequiredService<DataSourceContext>();
    //    var clients = Services.GetRequiredService<IClientService>();
    //    var deviceContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

    //    // Act
    //    var broker = await PostBroker();
    //    var home = await PostAndPutBrokerForHome(broker);
    //    var deviceId = await PostDevice(home);
    //    var operationId = await PostBooleanOperation(deviceId);
    //    var connection = clients.GetClient(broker);

    //    var operation = await deviceContext.Operations.FirstOrDefaultAsync(x => x.Id == operationId);
    //    Assert.NotNull(operation);

    //    var subscribtion = await context.Subscribtions.FirstOrDefaultAsync(x => x.Id == operation.DataSourceReferenceId);
    //    Assert.NotNull(subscribtion);

    //    var topic = subscribtion.Topic;

    //    await StartBrokerClient(broker);
    //    await AuthorizeClientAsUser(client);
    //    var response = await client.PutAsync($"{_baseOperationsPath}/{operationId}/action", putOperation);

    //    // Assert
    //    Assert.True(connection.IsSuccess);
    //    Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    //    Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
    //    Assert.True(testHarrness.Consumed.Select<MessageOperationProcessedEvent>().Any());
    //}
}
